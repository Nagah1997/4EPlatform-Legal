using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails
{
    public class GetAllByTeamMemberTypeWithDetailsResponse : ResponsePagination
    {
        public List<GetAllByTeamMemberTypeWithDetailsDto> Members { get; set; } = new List<GetAllByTeamMemberTypeWithDetailsDto>();
    }
}
