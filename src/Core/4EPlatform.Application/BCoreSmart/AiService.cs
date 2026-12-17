using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.BCoreSmart
{
    /// <summary>
    /// The smart assistant services. Each one maps to an endpoint and a history action.
    /// StudyReview and ProjectReview share one endpoint but record different actions.
    /// </summary>
    public enum AiService
    {
        Brief = 1,                  // /brief/v2
        Classify = 2,               // /classify/v4
        Keyphrases = 3,             // /keyphrases/v4
        Review = 4,                 // /smart-review/v2
        StatementOfClaim = 5,       // /pleading/v2/statement-of-claim
        ReplyMemorandum = 6,        // /pleading/v2/reply-memorandum/from-files
        AppealObjection = 7,        // /pleading/v2/appeal-objection/from-files
        SufficiencyMemorandum = 8,  // /pleading/v2/sufficiency-memorandum/from-files
    }

    /// <summary>Request shape expected by the remote service.</summary>
    public enum AiTransport
    {
        Multipart = 1,  // multipart/form-data
        Form = 2,       // application/x-www-form-urlencoded
        Query = 3       // GET + query string
    }

    public class AiServiceDescriptor
    {
        public string Endpoint { get; init; } = string.Empty;
        public HistoryAction Action { get; init; }
        public AiTransport Transport { get; init; }

        /// <summary>HTTP method. Only matters for Form transport (POST vs PATCH).</summary>
        public string Method { get; init; } = "POST";

        /// <summary>Service name as bcoresmart knows it, used for the service_name parameter.</summary>
        public string ServiceName { get; init; } = string.Empty;

        /// <summary>
        /// Whether a call to this service is written to the study history. The instructional
        /// memory endpoints configure the assistant rather than acting on a study, so they are
        /// proxied without recording anything.
        /// </summary>
        public bool RecordHistory { get; init; } = true;

        public static readonly IReadOnlyDictionary<AiService, AiServiceDescriptor> Map =
            new Dictionary<AiService, AiServiceDescriptor>
            {
                [AiService.Brief] = new()
                {
                    Endpoint = "/brief/v2",
                    Action = HistoryAction.SmartBreif,          // تحليل ذكي للملف
                    Transport = AiTransport.Multipart,
                    ServiceName = "brief"
                },
                [AiService.Classify] = new()
                {
                    Endpoint = "/litigation/classify",
                    Action = HistoryAction.SmartClassification,   // تصنيف ذكي للدراسة
                    Transport = AiTransport.Multipart,
                    ServiceName = "classification"
                },
                [AiService.Keyphrases] = new()
                {
                    Endpoint = "/keyphrases/v4",
                    Action = HistoryAction.SmartKeyphrasesSuggestion,  // اقتراح ذكي للكلمات المفتاحية
                    Transport = AiTransport.Multipart,
                    ServiceName = "keyphrases"
                },
                [AiService.Review] = new()
                {
                    Endpoint = "/smart-review/v2",
                    Action = HistoryAction.SmartReview,  
                    Transport = AiTransport.Multipart,
                    ServiceName = "smart_review"
                },
                [AiService.StatementOfClaim] = new()
                {
                    Endpoint = "/pleading/v2/statement-of-claim",
                    Action = HistoryAction.SmartStatementOfClaim,
                    Transport = AiTransport.Multipart,
                    ServiceName = "pleading_statement_of_claim"
                },
                [AiService.ReplyMemorandum] = new()
                {
                    Endpoint = "/pleading/v2/reply-memorandum/from-files",
                    Action = HistoryAction.SmartReplyMemorandum,
                    Transport = AiTransport.Multipart,
                    ServiceName = "pleading_reply_memorandum"
                },
                [AiService.AppealObjection] = new()
                {
                    Endpoint = "/pleading/v2/appeal-objection/from-files",
                    Action = HistoryAction.SmartAppealObjection,
                    Transport = AiTransport.Multipart,
                    ServiceName = "pleading_appeal_objection"
                },
                [AiService.SufficiencyMemorandum] = new()
                {
                    Endpoint = "/pleading/v2/sufficiency-memorandum/from-files",
                    Action = HistoryAction.SmartSufficiencyMemorandum,
                    Transport = AiTransport.Multipart,
                    ServiceName = "pleading_sufficiency_memorandum"
                },
            };

        public static AiServiceDescriptor Of(AiService service) => Map[service];
    }
}
