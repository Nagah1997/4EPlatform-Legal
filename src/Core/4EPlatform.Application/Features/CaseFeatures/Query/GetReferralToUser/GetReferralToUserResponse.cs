using _4EPlatform.Application.Features.TeamMember.Query.GetAllByTeamMemberTypeWithDetails;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetReferralToUser
{
    public class GetReferralToUserResponse
    {
        public string FullName { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public string ImgUrl  { get; set; }
        public List<TeamMemberTypeWithDetailsVacationDto> Vacations { get; set; } = new List<TeamMemberTypeWithDetailsVacationDto>();

    }

}
