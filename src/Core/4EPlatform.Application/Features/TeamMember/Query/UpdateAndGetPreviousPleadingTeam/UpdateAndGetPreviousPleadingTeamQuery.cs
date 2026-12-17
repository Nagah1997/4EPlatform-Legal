using _4EPlatform.Application.Features.TeamMember.Query.GetTeamMemberByCaseId;
using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.TeamMember.Query.UpdateAndGetPreviousPleadingTeam
{
    public class UpdateAndGetPreviousPleadingTeamQuery : IRequest<Result<GetTeamMemberByCaseIdResponse>>
    {
        public UpdateAndGetPreviousPleadingTeamRequest Request { get; set; }

        public UpdateAndGetPreviousPleadingTeamQuery(UpdateAndGetPreviousPleadingTeamRequest request)
        {
            Request = request;
        }
    }
}
