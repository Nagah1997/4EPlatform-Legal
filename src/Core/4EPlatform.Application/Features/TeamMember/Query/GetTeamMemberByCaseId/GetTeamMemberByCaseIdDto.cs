namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId
{
    public class GetTeamMemberByCaseIdDto
    {
        public Guid Id { get; set; }
        public int Index { get; set; }
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? ExternalUserName { get; set; }
        public int MemberWeight { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public CaseMemberProgress CaseMemberProgress { get; set; }
        public bool IsRepresntor { get; set; } = false; // البديل
        public Guid CaseId { get; set; }
        public bool IsActive { get; set; }
        public TeamMemberChangeType teamMemberChangeType { get; set; }
        public List<CaseStageTeamMemberDto>? CaseStageTeamMemberDto { get; set; }
        public string? ImageUrl { get; set; }
        public List<TeamMemberVacationDto>? Vacations { get; set; }
    }

    public class TeamMemberVacationDto
    {
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? Title { get; set; }
    }

}
