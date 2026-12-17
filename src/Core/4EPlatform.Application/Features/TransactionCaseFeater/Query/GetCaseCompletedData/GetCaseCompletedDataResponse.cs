
namespace _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseCompletedData
{
    public class GetCaseCompletedDataResponse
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

    public class AttachmentCaseDto
    {
        public Guid? Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? LkAttachmentTypeNameAr { get; set; }
        public string? LkAttachmentTypeNameEn { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public string? LkSecretLevelNameAr { get; set; }
        public string? LkSecretLevelNameEn { get; set; }
        public CaseAttachmentType CaseAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; } = false;
        public UrlType UrlType { get; set; }
    }
}
