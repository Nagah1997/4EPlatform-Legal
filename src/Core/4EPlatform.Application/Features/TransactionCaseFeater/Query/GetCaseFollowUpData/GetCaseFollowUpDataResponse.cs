

using _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseCompletedData;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseFollowUpData
{
    public class GetCaseFollowUpDataResponse
    {
        public bool HaveData { get; set; } = false;
        public Guid? TransactionRelatedId { get; set; }
        public Guid? TransactionsId { get; set; }
        public int? Reference { get; set; }
        public Guid? ReferenceId { get; set; }
        public int? TransactionRelatedStatus { get; set; }
        public string? Note { get; set; }
        public DateTime? CreatedOn { get; set; }

        public List<AttachmentCaseDto>? Attachments { get; set; } = new List<AttachmentCaseDto>();
    }
}
