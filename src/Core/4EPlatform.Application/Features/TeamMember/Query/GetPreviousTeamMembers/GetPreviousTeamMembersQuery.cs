namespace _4EPlatform.Application.Features.TeamMember.Query.GetPreviousTeamMembers
{
    public class GetPreviousTeamMembersQuery : IRequest<Result<GetPreviousTeamMembersResponse>>
    {
        public Guid CaseId { get; set; }
    }
}
