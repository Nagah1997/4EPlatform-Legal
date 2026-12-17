using _4EPlatform.Application.Features.StudyAiFeature.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Ingration.AI.Command.Brief
{
    public class BriefRequest
        : BaseRequest, IReasoningAware, ISessionAware,
          ICommentAware, IAudioCommentAware
    {
        // ========== من IReasoningAware ==========
        public string ? IncludeReasoning { get; set; }

        // ========== من ISessionAware ==========
        public string? SessionId { get; set; }

        // ========== من ICommentAware ==========
        public string? AdditionalComment { get; set; }
        public List<IFormFile>? AdditionalCommentFiles { get; set; }

        // ========== من IAudioCommentAware ==========
        public IFormFile? AdditionalCommentAudio { get; set; }

        // ========== خاص بـ brief ==========
        public string DisplayFormat { get; set; } = "points";
        public string? OutputLength { get; set; }
        public string? Feedback { get; set; }

        public override Dictionary<string, string?> ToFields()
        {
            var fields = base.ToFields();
            fields["display_format"] = DisplayFormat;
            fields["output_length"] = OutputLength;
            fields["feedback"] = Feedback;

            return fields
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}
