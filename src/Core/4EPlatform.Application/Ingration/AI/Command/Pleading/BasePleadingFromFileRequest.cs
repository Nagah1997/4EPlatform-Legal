namespace _4EPlatform.Application.Ingration.AI.Command.Pleading
{
    public abstract class BasePleadingFromFileRequest
    {
        // ========== خيار 1: رفع ملفات ==========
        /// <summary>صحيفة الدعوى (PDF/DOCX/TXT)</summary>
        public IFormFile? ClaimFile { get; set; }

        /// <summary>المذكرات / الحكم الطعين / مذكرات سابقة (كرّر المفتاح لعدة ملفات)</summary>
        public List<IFormFile>? MemoFiles { get; set; }

        // ========== خيار 2: روابط ==========
        /// <summary>رابط صحيفة الدعوى — بديل عن ClaimFile</summary>
        public string? ClaimUrl { get; set; }

        /// <summary>روابط المذكرات — رابط لكل سطر أو مفصولة بفواصل</summary>
        public string? MemoUrls { get; set; }

        // ========== بيانات مشتركة ==========
        public string? Comment { get; set; }
        public string? SignatoryName { get; set; }
        public string? SignatoryCapacity { get; set; }
        public string? CaseId { get; set; }
        public string? RestoreOriginalData { get; set; }

        /// <summary>الحصول على الـ payload الكامل بدلاً من نص المستند فقط (?full=true)</summary>
        public bool Full { get; set; } = false;

        public virtual bool HasAnySource() =>
            (ClaimFile is not null && ClaimFile.Length > 0)
            || (MemoFiles is not null && MemoFiles.Any(f => f.Length > 0))
            || !string.IsNullOrWhiteSpace(ClaimUrl)
            || !string.IsNullOrWhiteSpace(MemoUrls);

        public virtual List<KeyValuePair<string, IFormFile>> ToFiles()
        {
            var files = new List<KeyValuePair<string, IFormFile>>();

            if (ClaimFile is not null && ClaimFile.Length > 0)
                files.Add(new("claim_file", ClaimFile));

            if (MemoFiles is not null)
            {
                foreach (var file in MemoFiles.Where(f => f.Length > 0))
                    files.Add(new("memo_files", file));
            }

            return files;
        }
    }
}
