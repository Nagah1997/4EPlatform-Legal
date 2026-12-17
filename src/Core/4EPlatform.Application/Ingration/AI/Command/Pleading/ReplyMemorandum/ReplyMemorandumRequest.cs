namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.ReplyMemorandum
{
    public class ReplyMemorandumRequest : BasePleadingFromFileRequest
    {
        // ========== بيانات خاصة بمذكرة الرد ==========
        /// <summary>اسم المحكمة</summary>
        public string? CourtName { get; set; }

        /// <summary>رقم الدعوى / القضية</summary>
        public string? ClaimNumber { get; set; }

        /// <summary>موضوع الدعوى</summary>
        public string? ClaimSubject { get; set; }

        /// <summary>اسم الخصم / المدعي</summary>
        public string? OpponentName { get; set; }

        /// <summary>رقم هوية الخصم</summary>
        public string? OpponentIdentifier { get; set; }

        /// <summary>اسم المدعى عليه</summary>
        public string? DefendantName { get; set; }

        /// <summary>الدفوع الشكلية</summary>
        public string? FormalDefenses { get; set; }

        /// <summary>الأسانيد النظامية</summary>
        public string? StatutoryBases { get; set; }

        public string? BogStageDocUrls { get; set; }

        /// <summary>نص المذكرة</summary>
        public string? MemoText { get; set; }

        /// <summary>روابط مستندات مرحلة الخصم (رابط لكل سطر أو مفصولة بفواصل)</summary>
        public string? OpponentStageDocUrls { get; set; }
        public Dictionary<string, string?> ToFields()
        {
            var dict = new Dictionary<string, string?>
            {
                ["comment"] = Comment,
                ["court_name"] = CourtName,
                ["claim_number"] = ClaimNumber,
                ["claim_subject"] = ClaimSubject,
                ["opponent_name"] = OpponentName,
                ["opponent_identifier"] = OpponentIdentifier,
                ["defendant_name"] = DefendantName,
                ["formal_defenses"] = FormalDefenses,
                ["statutory_bases"] = StatutoryBases,
                ["signatory_name"] = SignatoryName,
                ["signatory_capacity"] = SignatoryCapacity,
                ["case_id"] = CaseId,
                ["restore_original_data"] = RestoreOriginalData,
                ["claim_url"] = ClaimUrl,
                ["memo_urls"] = MemoUrls,
                ["bog_stage_doc_urls"] = BogStageDocUrls,
                ["memo_text"] = MemoText,
                ["opponent_stage_doc_urls"] = OpponentStageDocUrls
        };

            return dict
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}
