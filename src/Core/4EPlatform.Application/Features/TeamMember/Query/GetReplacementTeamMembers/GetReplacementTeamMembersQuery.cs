namespace _4EPlatform.Application.Features.TeamMember.Query.GetReplacementTeamMembers
{
    public class GetReplacementTeamMembersQuery : IRequest<Result<GetReplacementTeamMembersResponse>>
    {
        public Guid TeamMemberId { get; set; }
    }
}