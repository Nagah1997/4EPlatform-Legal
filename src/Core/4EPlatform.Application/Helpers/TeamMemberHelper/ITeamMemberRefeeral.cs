namespace _4EPlatform.Application.Helpers.TeamMemberHelper
{
    public interface ITeamMemberRefeeral
    {
        Task<TeamMemberType?> GetRoleForLogiinUser(Guid caseId);

    }
}
