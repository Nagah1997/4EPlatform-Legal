using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Draft
{
    public class DraftTranscationCaseRequest
    {
        public Guid? Id { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string CaseName { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? SummaryOfTheLawsuit { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? LawsuitDescription { get; set; }
        public Guid LKSecertLevelId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Attribution { get; set; } // أسانيد
        [PreventInjection(allowNewLines: true)]
        public string? TracsactionNumber { get; set; }
        public Guid? TransactionId { get; set; }
        public Guid? LKPleadingStageId { get; set; }  // مرحلة الترافع 
        public Guid? LKCaseStatusId { get; set; } // حالة القضيه 
        public ExectionDocument? ExectionDocument { get; set; } // سند التنفيذ
        [PreventInjection(allowNewLines: true)]
        public string? JudgmentNumber { get; set; }

        public List<TransactionAttachmentsDTO> TransactionAttachments { get; set; } = new List<TransactionAttachmentsDTO>();
        public List<ExtraAttachmentsDTO> ExtraAttachments { get; set; } = new List<ExtraAttachmentsDTO>();
    }
}
