namespace _4EPlatform.Application.Features.TeamMember.Command.ChangeTeamMember
{
    public class ChangeTeamMemberRquest
    {
        public Guid CaseTeamMemberId { get; set; }
        public Guid NewUserId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
    }
}
