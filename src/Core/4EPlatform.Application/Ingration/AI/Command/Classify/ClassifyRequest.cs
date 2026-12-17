using _4EPlatform.Application.Features.StudyAiFeature.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Ingration.AI.Command.Classify
{
    public class ClassifyRequest
         : BaseRequest, IReasoningAware, ICommentAware
    {
        // ========== من IReasoningAware ==========
        public string ? IncludeReasoning { get; set; }

        // ========== من ICommentAware ==========
        public string? AdditionalComment { get; set; }
        public List<IFormFile>? AdditionalCommentFiles { get; set; }

        // ========== خاص بـ classify ==========
        public int TopMain { get; set; } = 1;
        public int TopSub { get; set; } = 1;
        public int TopSubSub { get; set; } = 1;
        public string? FeedbackItems { get; set; }
        public string? TreeId { get; set; }

        public override Dictionary<string, string?> ToFields()
        {
            var fields = base.ToFields();
            fields["top_main"] = TopMain.ToString();
            fields["top_sub"] = TopSub.ToString();
            fields["top_sub_sub"] = TopSubSub.ToString();
            fields["feedback"] = FeedbackItems;
            fields["tree_id"] = TreeId;

            return fields
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}

