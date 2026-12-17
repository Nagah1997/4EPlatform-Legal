using _4EPlatform.Application.Features.StudyAiFeature.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Ingration.AI.Command.SmartReview
{
    public class SmartReviewRequest
      : BaseRequest, ICommentAware, IAudioCommentAware
    {
        // ========== خاص بـ smart-review ==========
        /// <summary>reviewed_text | comparison</summary>
        public string OutputMode { get; set; } = "reviewed_text";

        /// <summary>spelling_errors | grammar_errors | formal_rewrite | JSON array</summary>
        public string ReviewTypes { get; set; } = "spelling_errors";


        // ========== من ICommentAware ==========
        public string? AdditionalComment { get; set; }
        public List<IFormFile>? AdditionalCommentFiles { get; set; }

        // ========== من IAudioCommentAware ==========
        public IFormFile? AdditionalCommentAudio { get; set; }

        public override Dictionary<string, string?> ToFields()
        {
            var fields = base.ToFields();
            fields["output_mode"] = OutputMode;
            fields["review_types"] = ReviewTypes;

            return fields
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}
