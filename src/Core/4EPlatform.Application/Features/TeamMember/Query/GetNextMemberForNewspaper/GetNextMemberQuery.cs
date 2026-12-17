using MediatR;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetNextMemberForNewspaper
{
    public class GetNextMemberQuery : IRequest<Result<GetNextMemberResponse>>
    {
        public GetNextMemberRequest requestdto { get; set; }
    }
}
