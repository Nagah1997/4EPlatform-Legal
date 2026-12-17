namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess
{
    public class GetTeamMembersForProcessDto
    {
        public int CaseWeight { get; set; }
        public List<CaseTeamMemberDto> TeamMembers { get; set; } 
    }
    public class CaseTeamMemberDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string FullName { get; set; }
        public string? Image { get; set; }
        public string? Email { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public StageTeamMemberType StageTeamMemberType { get; set; }
        public Guid LKSecertLevelId { get; set; }
        public string SecertLevelNameAr { get; set; }
        public string SecertLevelNameEn { get; set; }
        public int AssigneeWeight { get; set; }
        public int? MemberWeights { get; set; }
        public int? PreviousExperience { get; set; }
        public bool IsRepresntor { get; set; }
        public bool IsActive { get; set; }
        public List<TeamMembersForProcessmemberPremissionsDto> memberPremissions { get; set; } = new List<TeamMembersForProcessmemberPremissionsDto>();
        public List<TeamMembersForProcessVacationDto> Vacations { get; set; } = new List<TeamMembersForProcessVacationDto>();
    }
    public class TeamMembersForProcessmemberPremissionsDto
    {
        public Guid actionPermissionId { get; set; }
    }
    public class TeamMembersForProcessVacationDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Title { get; set; }
    }
}
