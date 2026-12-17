namespace _4EPlatform.Application.Features.TeamMember.Command.ActiveTeamMember
{
   
    public class ActiveTeamMemberRquset
    {
        public Guid CaseTeamMemberId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
    }
}
