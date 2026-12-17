using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId
{
    public class GetCaseHistoryByCaseIdDto
    {
        public string? Id { get; set; }
        public string? TableName { get; set; }
        public HistoryAction? Action { get; set; }
        public string? CreatedBy { set; get; }
        public DateTime? CreatedOn { set; get; }
        public string? OrgNameAr { get; set; }
        public string? OrgNameEn { get; set; }
        public TeamMemberType? FromUserType { get; set; }
        public TeamMemberType? ToTeamMemberType { get; set; }
        public string? CaseNumber { get; set; }
        public string? Note { get; set; }
        public string? ToUserId { get; set; }
        public string? RecordId { get; set; }
        public string? ToUserName { get; set; }
        public string? ToUserImage { get; set; }
        public string? FromUserName { get; set; }
        public string? FromUserImage { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public Dictionary<string, object>? OldValueParsed { get; set; }
        public Dictionary<string, object>? NewValueParsed { get; set; }
        public bool? IsFromAi { get; set; }
        public List<HistoryFeedbackDto> Feedbacks { get; set; } = new();

    }
}
