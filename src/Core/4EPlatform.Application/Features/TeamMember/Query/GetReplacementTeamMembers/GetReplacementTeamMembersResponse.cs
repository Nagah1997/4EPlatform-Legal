using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetReplacementTeamMembers
{
    public class GetReplacementTeamMembersResponse
    {
        public List<CaseTeamMemberDto> ReplacementMembers { get; set; } = new();
    }
}
