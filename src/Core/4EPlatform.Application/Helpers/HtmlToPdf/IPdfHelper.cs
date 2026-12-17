namespace _4EPlatform.Application.Helpers.HtmlToPdf
{
    /// <summary>
    /// In-process HTML-to-PDF conversion (logic copied from 4EPlatform_API_Common PdfService.ConvertHtmlToPdfWithBorderSplitAsync).
    /// </summary>
    public interface IPdfHelper
    {
        /// <summary>Renders the HTML to PDF bytes (A4, Cairo font, bordered cards split across pages).</summary>
        Task<byte[]> ConvertHtmlToPdfAsync(string html, CancellationToken cancellationToken = default);

        /// <summary>
        /// Renders the HTML to PDF and saves it under wwwroot/Uploads/{folderName}.
        /// Returns the relative path (e.g. "wwwroot/Uploads/CaseNewsPapers/{guid}.pdf") to store in FilePath.
        /// Throws if conversion or saving fails.
        /// </summary>
        Task<string> GenerateAndSaveAsync(string html, string folderName, IWebHostEnvironment hosting, CancellationToken cancellationToken = default);

        /// <summary>Best-effort deletion of a previously generated file under wwwroot/Uploads. Never throws.</summary>
        void DeleteGeneratedFile(string? relativePath, IWebHostEnvironment hosting);
    }
}

