namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMembersForCaseProcess
{
    public class GetTeamMembersForProcessQuery : IRequest<Result<GetTeamMembersForProcessResponse>>
    {
        public Guid CaseId { get; set; }
    }
}
