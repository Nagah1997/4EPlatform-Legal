namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.AppealObjection
{
    public class AppealObjectionRequest : BasePleadingFromFileRequest
    {
        // ========== بيانات خاصة بصحيفة الاعتراض ==========
        /// <summary>النتيجة المطلوبة / الطلبات الختامية (مثل: قبول الاعتراض شكلاً، وفي الموضوع نقض الحكم محل الاعتراض)</summary>
        public string? RequestedOutcome { get; set; }

        /// <summary>الأسانيد النظامية</summary>
        public string? StatutoryBases { get; set; }

        public Dictionary<string, string?> ToFields()
        {
            var dict = new Dictionary<string, string?>
            {
                ["comment"] = Comment, // أسباب الطعن — سبب لكل سطر
                ["requested_outcome"] = RequestedOutcome,
                ["statutory_bases"] = StatutoryBases,
                ["signatory_name"] = SignatoryName,
                ["signatory_capacity"] = SignatoryCapacity,
                ["case_id"] = CaseId,
                ["restore_original_data"] = RestoreOriginalData,
                ["claim_url"] = ClaimUrl,
                ["memo_urls"] = MemoUrls
            };

            return dict
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}
