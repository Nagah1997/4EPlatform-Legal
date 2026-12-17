namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.SufficiencyMemorandum
{
    public class SufficiencyMemorandumRequest : BasePleadingFromFileRequest
    {
        // ========== بيانات خاصة بمذكرة الكفاية ==========
        /// <summary>روابط مستندات مرحلة البوغ (رابط لكل سطر أو مفصولة بفواصل)</summary>
        public string? BogStageDocUrls { get; set; }

        /// <summary>نص المذكرة</summary>
        public string? MemoText { get; set; }

        /// <summary>روابط مستندات مرحلة الخصم (رابط لكل سطر أو مفصولة بفواصل)</summary>
        public string? OpponentStageDocUrls { get; set; }

        public Dictionary<string, string?> ToFields()
        {
            var dict = new Dictionary<string, string?>
            {
                ["comment"] = Comment, // ما يتمسك به الديوان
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
