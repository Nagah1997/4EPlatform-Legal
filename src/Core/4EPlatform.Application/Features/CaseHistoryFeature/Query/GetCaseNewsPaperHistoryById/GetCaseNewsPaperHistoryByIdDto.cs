namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById
{
    public class GetCaseNewsPaperHistoryByIdDto
    {
        public string? Id { get; set; }
        public string TableName { get; set; }
        public string? Note { get; set; }
        public HistoryAction? Action { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string CreatedBy { set; get; }
        public string CreatedByImgUrl { set; get; }
        public TeamMemberType? CreatedTeamMemberType { set; get; }
        public string CreatedByRoles { set; get; } = string.Empty;
        public DateTime CreatedOn { set; get; }
        public string OrgNameAr { get; set; }
        public string OrgNameEn { get; set; }
        public Dictionary<string, object>? OldValueParsed { get; set; }
        public Dictionary<string, object>? NewValueParsed { get; set; }
        public bool IsFromAi { get; set; }
        public List<HistoryFeedbackDto> Feedbacks { get; set; } = new();
    }

}
