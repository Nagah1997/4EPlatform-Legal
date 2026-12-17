namespace _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId
{
    public class GetTeamMemberByCaseIdQuery : IRequest<Result<GetTeamMemberByCaseIdResponse>>
    {
        public GetTeamMemberByCaseIdRequest requestdto { get; set; }

        public GetTeamMemberByCaseIdQuery(GetTeamMemberByCaseIdRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}
