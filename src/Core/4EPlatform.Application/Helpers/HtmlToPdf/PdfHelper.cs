using PuppeteerSharp;
using PuppeteerSharp.Media;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Helpers.HtmlToPdf
{
    /// <summary>
    /// In-process HTML-to-PDF helper. The conversion pipeline is a copy of
    /// 4EPlatform_API_Common PdfService.ConvertHtmlToPdfWithBorderSplitAsync
    /// (EnsureCharset -> RemoveExternalFontLinks -> InjectCairoFont -> render -> border split), without watermark.
    /// </summary>
    public class PdfHelper : IPdfHelper
    {
        private const int PlainMarginPx = 24;
        private static readonly TimeSpan ConversionTimeout = TimeSpan.FromSeconds(90);

        // Limit concurrent Chrome pages so a burst of approvals cannot exhaust server memory.
        private static readonly SemaphoreSlim ConcurrencyLimiter = new SemaphoreSlim(2, 2);

        private static string? _fontRegularBase64;
        private static string? _fontMediumBase64;
        private static string? _fontSemiBoldBase64;
        private static string? _fontBoldBase64;
        private static string? _fontLightBase64;
        private static readonly object FontLock = new object();

        private readonly PuppeteerBrowserService _browserService;
        private readonly ILogger<PdfHelper> _logger;

        public PdfHelper(PuppeteerBrowserService browserService, ILogger<PdfHelper> logger)
        {
            _browserService = browserService;
            _logger = logger;
        }

        public async Task<string> GenerateAndSaveAsync(
            string html, string folderName, IWebHostEnvironment hosting, CancellationToken cancellationToken = default)
        {
            var pdfBytes = await ConvertHtmlToPdfAsync(html, cancellationToken);
            return await UploadHelper.Helpers.Upload.UploadBytesAsync(pdfBytes, ".pdf", hosting, folderName, cancellationToken);
        }

        // Folders this helper's callers generate PDFs into. Only files inside them are ever deleted, because
        // FilePath can also hold a user-uploaded attachment (e.g. CaseStageDocs) that must never be removed.
        public const string NewsPapersFolder = "CaseNewsPapers";
        public const string FinalReportsFolder = "FinalReports";

        /// <summary>True when the path points at a PDF produced by this helper (not a user-uploaded attachment).</summary>
        public static bool IsGeneratedPath(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return false;

            var normalized = "/" + relativePath.Replace('\\', '/').TrimStart('/');
            return !normalized.Contains("..", StringComparison.Ordinal) &&
                   (normalized.Contains($"/Uploads/{NewsPapersFolder}/", StringComparison.OrdinalIgnoreCase) ||
                    normalized.Contains($"/Uploads/{FinalReportsFolder}/", StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteGeneratedFile(string? relativePath, IWebHostEnvironment hosting)
        {
            if (IsGeneratedPath(relativePath))
                UploadHelper.Helpers.Upload.DeleteFile(relativePath, hosting);
        }

        public async Task<byte[]> ConvertHtmlToPdfAsync(string html, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(html))
                throw new ArgumentException("HTML content is required.", nameof(html));

            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(ConversionTimeout);
            var token = timeoutCts.Token;

            await ConcurrencyLimiter.WaitAsync(token);
            try
            {
                var prepared = InjectCairoFont(RemoveExternalFontLinks(EnsureCharset(html)));

                var browser = await _browserService.GetBrowserAsync().WaitAsync(token);
                using var page = await browser.NewPageAsync().WaitAsync(token);

                // The HTML is rendered in a real browser: block every network/file request so
                // untrusted markup cannot reach internal services or local files. Only inline (data:) content is allowed.
                await page.SetRequestInterceptionAsync(true);
                page.Request += async (_, e) =>
                {
                    var url = e.Request.Url ?? string.Empty;
                    if (url.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
                        url.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
                        await e.Request.ContinueAsync();
                    else
                        await e.Request.AbortAsync();
                };

                await page.SetContentAsync(prepared, new NavigationOptions
                {
                    WaitUntil = new[] { WaitUntilNavigation.DOMContentLoaded },
                    Timeout = 60000
                }).WaitAsync(token);

                await ApplyBorderSplitOnlyAsync(page, PlainMarginPx, PlainMarginPx).WaitAsync(token);

                var pdfBytes = await page.PdfDataAsync(new PdfOptions
                {
                    Format = PaperFormat.A4,
                    PrintBackground = true,
                    PreferCSSPageSize = false,
                    MarginOptions = new MarginOptions
                    {
                        Top = $"{PlainMarginPx}px",
                        Bottom = $"{PlainMarginPx}px",
                        Left = "0px",
                        Right = "0px"
                    }
                }).WaitAsync(token);

                _logger.LogInformation("[PdfHelper] PDF generated: {Size} bytes", pdfBytes.Length);
                return pdfBytes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[PdfHelper] HTML to PDF conversion failed");
                throw;
            }
            finally
            {
                ConcurrencyLimiter.Release();
            }
        }

        // Makes bordered cards split cleanly across pages (copied from Common).
        private async Task ApplyBorderSplitOnlyAsync(IPage page, int topPx, int bottomPx)
        {
            await page.EmulateMediaTypeAsync(MediaType.Print);

            await page.AddStyleTagAsync(new AddTagOptions
            {
                Content = $@"
            @page {{
                size: A4;
                margin: {topPx}px 0 {bottomPx}px 0 !important;
            }}
            @media print {{
                html, body {{ height: auto !important; overflow: visible !important; }}
                table.layout, table.layout > tbody, table.layout > tbody > tr,
                table.layout > tbody > tr > td {{ display: block !important; width: 100% !important; }}
            }}"
            });

            var bordered = await page.EvaluateFunctionAsync<int>(@"() => {
        let n = 0;
        for (const el of document.body.querySelectorAll('*')) {
            const cs = getComputedStyle(el);
            if (/^table|^inline$/.test(cs.display)) continue;

            const ok = ['Top','Right','Bottom','Left'].every(s =>
                parseFloat(cs['border' + s + 'Width']) > 0 &&
                cs['border' + s + 'Style'] !== 'none');
            if (!ok) continue;

            el.style.setProperty('box-decoration-break', 'clone');
            el.style.setProperty('-webkit-box-decoration-break', 'clone');
            n++;
        }
        return n;
    }");

            _logger.LogDebug("[PdfHelper] Bordered elements cloned: {Count}", bordered);
        }

        private static string EnsureCharset(string html)
        {
            if (html.Contains("charset", StringComparison.OrdinalIgnoreCase))
                return html;

            if (html.Contains("<head>", StringComparison.OrdinalIgnoreCase))
                return Regex.Replace(html, "<head>", "<head><meta charset='UTF-8'>", RegexOptions.IgnoreCase);

            if (html.Contains("<html", StringComparison.OrdinalIgnoreCase))
            {
                var idx = html.IndexOf('>', html.IndexOf("<html", StringComparison.OrdinalIgnoreCase)) + 1;
                return html.Insert(idx, "<head><meta charset='UTF-8'></head>");
            }

            return "<meta charset='UTF-8'>" + html;
        }

        private static string RemoveExternalFontLinks(string html)
        {
            html = Regex.Replace(
                html,
                @"<link[^>]*(fonts\.googleapis\.com|fonts\.gstatic\.com|use\.typekit\.net|use\.fontawesome\.com)[^>]*/?>",
                "",
                RegexOptions.IgnoreCase);

            html = Regex.Replace(
                html,
                @"@import\s+url\s*\(\s*['""]?https?://fonts\.[^)]+['""]?\s*\)\s*;?",
                "",
                RegexOptions.IgnoreCase);

            return html;
        }

        private string InjectCairoFont(string html)
        {
            try
            {
                LoadAllFonts();

                var fontStyle = $@"
<style id='cairo-injection'>
    @font-face {{ font-family: 'Cairo'; src: url('data:font/truetype;base64,{_fontLightBase64}') format('truetype'); font-weight: 100; font-style: normal; font-display: block; }}
    @font-face {{ font-family: 'Cairo'; src: url('data:font/truetype;base64,{_fontRegularBase64}') format('truetype'); font-weight: 200; font-style: normal; font-display: block; }}
    @font-face {{ font-family: 'Cairo'; src: url('data:font/truetype;base64,{_fontMediumBase64}') format('truetype'); font-weight: 300; font-style: normal; font-display: block; }}
    @font-face {{ font-family: 'Cairo'; src: url('data:font/truetype;base64,{_fontSemiBoldBase64}') format('truetype'); font-weight: 400; font-style: normal; font-display: block; }}
    @font-face {{ font-family: 'Cairo'; src: url('data:font/truetype;base64,{_fontBoldBase64}') format('truetype'); font-weight: 500; font-style: normal; font-display: block; }}
    * {{ font-family: 'Cairo', Arial, sans-serif !important; }}
</style>";

                if (html.Contains("<head>", StringComparison.OrdinalIgnoreCase))
                    return Regex.Replace(html, "<head>", "<head>" + fontStyle, RegexOptions.IgnoreCase);

                if (html.Contains("</head>", StringComparison.OrdinalIgnoreCase))
                    return Regex.Replace(html, "</head>", fontStyle + "</head>", RegexOptions.IgnoreCase);

                return fontStyle + html;
            }
            catch (Exception ex)
            {
                // Same behaviour as Common: keep rendering with fallback fonts if Cairo cannot be loaded.
                _logger.LogError(ex, "[PdfHelper] Failed to inject Cairo font, falling back to default fonts");
                return html;
            }
        }

        private void LoadAllFonts()
        {
            if (_fontRegularBase64 != null)
                return;

            lock (FontLock)
            {
                if (_fontRegularBase64 != null)
                    return;

                var fontsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Fonts");
                if (!Directory.Exists(fontsDir))
                    throw new DirectoryNotFoundException($"Fonts directory not found: {fontsDir}");

                _fontMediumBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Medium.ttf"));
                _fontSemiBoldBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-SemiBold.ttf"));
                _fontBoldBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Bold.ttf"));
                _fontLightBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Light.ttf"));
                // Assigned last: it is the "all fonts loaded" marker checked above.
                _fontRegularBase64 = LoadFont(Path.Combine(fontsDir, "Cairo-Regular.ttf"));
            }
        }

        private static string LoadFont(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Font not found: {path}");

            return Convert.ToBase64String(File.ReadAllBytes(path));
        }
    }
}
