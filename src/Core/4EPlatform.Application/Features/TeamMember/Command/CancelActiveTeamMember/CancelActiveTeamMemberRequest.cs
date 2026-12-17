namespace _4EPlatform.Application.Features.TeamMember.Command.CancelActiveTeamMember
{
    public class CancelActiveTeamMemberRequest
    {
        /// <summary>
        /// The Id of the currently active substitute member (IsRepresntor = true, IsActive = true)
        /// whose activation should be cancelled, restoring the original member.
        /// </summary>
        public Guid CaseTeamMemberId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
    }
}
