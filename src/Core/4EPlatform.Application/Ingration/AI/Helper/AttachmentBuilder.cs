using UploadHelper.Helpers;

namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public static class AttachmentBuilder
    {
        public static async Task<List<CaseHistoryAttachment>> BuildAsync(
            Guid referenceId,
            Dictionary<string, string?> fields,
            IWebHostEnvironment _host,
            List<KeyValuePair<string, IFormFile>> files,
           
            CancellationToken ct = default)
        {
            var attachments = new List<CaseHistoryAttachment>();
            var folder = $"Case/{referenceId}/CaseAi";

            // الملفات
            foreach (var (key, file) in files)
            {
                string? path = null;
                try
                {
                    path = await Upload.UploadFileSmartAsync(file, _host, folder);
                }
                catch
                {
                    // نتجاهل فشل رفع ملف واحد ونكمل
                }

                attachments.Add(new CaseHistoryAttachment
                {
                    FieldName = key,
                    Name = file.FileName,
                    Path = path,
                  
                });
            }

            // الروابط
            foreach (var (key, val) in fields)
            {
                if (key.Contains("url", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(val))
                {
                    var urls = val.Split(new[] { '\r', '\n', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    foreach (var u in urls)
                    {
                        attachments.Add(new CaseHistoryAttachment
                        {
                            FieldName = key,
                            Name = u,
                            Path = u
                        });
                    }
                }
            }

            return attachments;
        }
    }
}
