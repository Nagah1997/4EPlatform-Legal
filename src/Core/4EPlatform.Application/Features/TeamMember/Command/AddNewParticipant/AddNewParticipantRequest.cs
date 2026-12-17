namespace _4EPlatform.Application.Features.TeamMember.Command.AddNewParticipant
{
    public class AddNewParticipantRequest
    {
        public List<ParticipantDto> Participants { get; set; } = new List<ParticipantDto>();
    }
    public class ParticipantDto
    {
        public Guid UserId { get; set; }
        public List<Guid> ActionPermissionIds { get; set; } = new List<Guid>();
    }
}
