namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.StatementOfClaim
{
    public class StatementOfClaimRequest
    {
        // ========== خيار 1: رفع ملفات ==========
        /// <summary>مستند الوقائع / صحيفة الدعوى (PDF/DOCX/TXT)</summary>
        public IFormFile? ClaimFile { get; set; }

        /// <summary>المستندات المؤيدة (كرّر المفتاح لعدة ملفات)</summary>
        public List<IFormFile>? SupportingFiles { get; set; }

        // ========== خيار 2: روابط ==========
        /// <summary>رابط مستند الوقائع — بديل عن ClaimFile</summary>
        public string? ClaimUrl { get; set; }

        /// <summary>روابط المستندات المؤيدة — رابط لكل سطر أو مفصولة بفواصل</summary>
        public string? SupportingUrls { get; set; }

        // ========== بيانات الدعوى ==========
        /// <summary>اسم المحكمة</summary>
        public string? CourtName { get; set; }

        /// <summary>اسم المدعي</summary>
        public string? ClaimantName { get; set; }

        /// <summary>اسم المدعى عليه</summary>
        public string? DefendantName { get; set; }

        /// <summary>رقم هوية المدعى عليه</summary>
        public string? DefendantIdentifier { get; set; }

        /// <summary>موضوع الدعوى</summary>
        public string? ClaimSubject { get; set; }

        /// <summary>ملخص الوقائع — يدويًا أو يُستخرج من الملفات/الروابط</summary>
        public string? FactsSummary { get; set; }

        /// <summary>سند الاختصاص — يدويًا أو يُستخرج</summary>
        public string? JurisdictionBasis { get; set; }

        /// <summary>أسانيد الطلب — سند لكل سطر</summary>
        public string? StatutoryBases { get; set; }

        /// <summary>تعليق / توجيه إضافي اختياري</summary>
        public string? Comment { get; set; }

        public string? SignatoryName { get; set; }
        public string? SignatoryCapacity { get; set; }
        public string? CaseId { get; set; }
        public string? RestoreOriginalData { get; set; }

        /// <summary>الحصول على الـ payload الكامل بدلاً من نص المستند فقط (?full=true)</summary>
        public bool Full { get; set; } = false;

        public bool HasAnySource() =>
            (ClaimFile is not null && ClaimFile.Length > 0)
            || (SupportingFiles is not null && SupportingFiles.Any(f => f.Length > 0))
            || !string.IsNullOrWhiteSpace(ClaimUrl)
            || !string.IsNullOrWhiteSpace(SupportingUrls)
            || !string.IsNullOrWhiteSpace(FactsSummary);

        public Dictionary<string, string?> ToFields()
        {
            var dict = new Dictionary<string, string?>
            {
                ["court_name"] = CourtName,
                ["claimant_name"] = ClaimantName,
                ["defendant_name"] = DefendantName,
                ["defendant_identifier"] = DefendantIdentifier,
                ["claim_subject"] = ClaimSubject,
                ["facts_summary"] = FactsSummary,
                ["jurisdiction_basis"] = JurisdictionBasis,
                ["statutory_bases"] = StatutoryBases,
                ["comment"] = Comment,
                ["signatory_name"] = SignatoryName,
                ["signatory_capacity"] = SignatoryCapacity,
                ["case_id"] = CaseId,
                ["restore_original_data"] = RestoreOriginalData,
                ["claim_url"] = ClaimUrl,
                ["supporting_urls"] = SupportingUrls
            };

            return dict
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public List<KeyValuePair<string, IFormFile>> ToFiles()
        {
            var files = new List<KeyValuePair<string, IFormFile>>();

            if (ClaimFile is not null && ClaimFile.Length > 0)
                files.Add(new("claim_file", ClaimFile));

            if (SupportingFiles is not null)
            {
                foreach (var file in SupportingFiles.Where(f => f.Length > 0))
                    files.Add(new("supporting_files", file));
            }

            return files;
        }
    }
}
