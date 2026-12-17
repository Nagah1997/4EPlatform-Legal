using PuppeteerSharp;
using System.Runtime.InteropServices;

namespace _4EPlatform.Application.Helpers.HtmlToPdf
{
    /// <summary>
    /// Keeps a single shared headless Chrome/Chromium instance alive and re-launches it if it dies.
    /// Copied from 4EPlatform_API_Common (PuppeteerBrowserService) and trimmed to what the Legal project needs.
    /// Register as a singleton.
    /// </summary>
    public class PuppeteerBrowserService : IAsyncDisposable
    {
        private IBrowser? _browser;
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private readonly ILogger<PuppeteerBrowserService> _logger;

        public PuppeteerBrowserService(ILogger<PuppeteerBrowserService> logger)
        {
            _logger = logger;
        }

        public async Task<IBrowser> GetBrowserAsync()
        {
            if (_browser?.IsClosed == false && _browser?.Process?.HasExited == false)
                return _browser;

            await _lock.WaitAsync();
            try
            {
                if (_browser?.IsClosed == false && _browser?.Process?.HasExited == false)
                    return _browser;

                if (_browser != null)
                {
                    try
                    {
                        await _browser.CloseAsync();
                        await _browser.DisposeAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Error disposing old browser instance");
                    }
                    finally
                    {
                        _browser = null;
                    }
                }

                var executablePath = await GetChromiumPathAsync();
                var launchOptions = new LaunchOptions
                {
                    Headless = true,
                    ExecutablePath = executablePath,
                    Args = GetChromiumArgs()
                };

                _logger.LogInformation("Launching Chromium on {OS} | Path: {Path}",
                    RuntimeInformation.OSDescription, launchOptions.ExecutablePath);

                _browser = await Puppeteer.LaunchAsync(launchOptions);

                _browser.Disconnected += async (_, _) =>
                {
                    _logger.LogWarning("Browser disconnected unexpectedly");
                    await _lock.WaitAsync();
                    try
                    {
                        _browser = null;
                    }
                    finally
                    {
                        _lock.Release();
                    }
                };

                return _browser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to launch browser on {OS}", RuntimeInformation.OSDescription);
                throw;
            }
            finally
            {
                _lock.Release();
            }
        }

        /// <summary>Resolves the Chrome/Chromium executable: PUPPETEER_EXECUTABLE_PATH first, then well-known OS locations, then BrowserFetcher.</summary>
        private async Task<string> GetChromiumPathAsync()
        {
            var envPath = Environment.GetEnvironmentVariable("PUPPETEER_EXECUTABLE_PATH");
            if (!string.IsNullOrEmpty(envPath) && File.Exists(envPath))
                return envPath;

            string[] candidates;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                candidates = new[]
                {
                    @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                    @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                    @"C:\Program Files\Chromium\Application\chrome.exe",
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        @"Google\Chrome\Application\chrome.exe"),
                    @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                    @"C:\Program Files\Microsoft\Edge\Application\msedge.exe"
                };
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                candidates = new[]
                {
                    "/usr/bin/chromium",
                    "/usr/bin/chromium-browser",
                    "/usr/bin/google-chrome",
                    "/usr/bin/google-chrome-stable",
                    "/snap/bin/chromium"
                };
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                candidates = new[]
                {
                    "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
                    "/Applications/Chromium.app/Contents/MacOS/Chromium"
                };
            }
            else
            {
                throw new PlatformNotSupportedException($"Unsupported OS: {RuntimeInformation.OSDescription}");
            }

            foreach (var path in candidates)
            {
                if (File.Exists(path))
                    return path;
            }

            _logger.LogInformation("System Chrome/Chromium not found; downloading via BrowserFetcher...");
            var browserFetcher = new BrowserFetcher();
            var installedBrowser = await browserFetcher.DownloadAsync();
            return installedBrowser.GetExecutablePath();
        }

        /// <summary>Hardened launch args. Includes container-safe flags on Linux and extra args from PUPPETEER_EXTRA_ARGS.</summary>
        private static string[] GetChromiumArgs()
        {
            var args = new List<string>
            {
                "--disable-gpu",
                "--no-first-run",
                "--disable-background-networking",
                "--disable-sync",
                "--disable-translate",
                "--disable-extensions",
                "--disable-plugins",
                "--disable-default-apps",
                "--mute-audio",
                "--block-new-web-contents",
                "--disable-remote-fonts",
                "--disable-local-storage",
                "--disable-shared-workers",
                "--disable-webgl",
                "--disable-javascript-harmony-shipping",
                "--disable-dev-shm-usage"
            };

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                args.Add("--no-sandbox");
                args.Add("--disable-setuid-sandbox");
            }

            var extraArgsRaw = Environment.GetEnvironmentVariable("PUPPETEER_EXTRA_ARGS");
            if (!string.IsNullOrWhiteSpace(extraArgsRaw))
            {
                args.AddRange(extraArgsRaw.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
            }

            return args.ToArray();
        }

        public async ValueTask DisposeAsync()
        {
            if (_browser != null)
            {
                try
                {
                    await _browser.CloseAsync();
                    await _browser.DisposeAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error disposing browser");
                }
                finally
                {
                    _browser = null;
                    _lock.Dispose();
                }
            }
        }
    }
}

