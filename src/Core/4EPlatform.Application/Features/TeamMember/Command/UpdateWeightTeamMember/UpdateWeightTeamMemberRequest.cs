using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.TeamMember.Command.UpdateWeightTeamMember
{
    public class UpdateWeightTeamMemberRequest
    {
        public List<TeamMemberWeightDto> TeamMembers { get; set; } = new();

    }
    public class TeamMemberWeightDto
    {
        public int Weight { get; set; }
        public TeamMemberType MemberType { get; set; }
        public bool IsRepresentor { get; set; }
    }
}

