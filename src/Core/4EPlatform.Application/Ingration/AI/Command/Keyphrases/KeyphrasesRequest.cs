using _4EPlatform.Application.Features.StudyAiFeature.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Ingration.AI.Command.Keyphrases
{
    public class KeyphrasesRequest
      : BaseRequest, IReasoningAware, ISessionAware, ICommentAware, IAudioCommentAware
    {
        // ========== من IReasoningAware ==========
        public string? IncludeReasoning { get; set; }

        // ========== من ISessionAware ==========
        public string? SessionId { get; set; }

        // ========== خاص بـ keyphrases ==========
        public int TopKeyphrases { get; set; } = 3;
        public string? Feedback { get; set; }

        public string? Doimin { get; set; } = "تقاضي";
      
        // ========== من ICommentAware ==========
        public string? AdditionalComment { get; set; }
        public List<IFormFile>? AdditionalCommentFiles { get; set; }

        // ========== من IAudioCommentAware ==========
        public IFormFile? AdditionalCommentAudio { get; set; }

        public override Dictionary<string, string?> ToFields()
        {
            var fields = base.ToFields();
            fields["top_keyphrases"] = TopKeyphrases.ToString();
            fields["feedback"] = Feedback;
            fields["domain"] = Doimin;

            return fields
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }
    }
}
