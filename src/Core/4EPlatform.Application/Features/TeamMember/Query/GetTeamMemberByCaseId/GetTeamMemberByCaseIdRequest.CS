namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId
{
    public class GetTeamMemberByCaseIdRequest
    {
        public Guid Id { get; set; }
        [PreventInjection]
        public string? Search { get; set; }
        public Guid? CaseStageId { get; set; }
        public List<TeamMemberType>? TeamMemberType { get; set; }=new List<TeamMemberType>();
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
