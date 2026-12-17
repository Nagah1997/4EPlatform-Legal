namespace _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam
{
    public class ProcessAndCreateTeamRequest
    {
        public Guid CaseId { get; set; }
        public int CaseWeight { get; set; }
        public virtual ICollection<CreateTeamMemberDto> TeamMembers { get; set; } = new HashSet<CreateTeamMemberDto>();

    }
    public class CreateTeamMemberDto
    {
        public Guid UserId { get; set; }
        public int? MemberWeight { get; set; }
        public TeamMemberType TeamMemberType { get; set; }
        public bool IsRepresntor { get; set; }
        public virtual ICollection<CreateMemberCasePermissionDto>? MemberPermissions { get; set; } = new HashSet<CreateMemberCasePermissionDto>();
    }
    public class CreateMemberCasePermissionDto
    {
        public Guid ActionPermissionId { get; set; }
    }
}
