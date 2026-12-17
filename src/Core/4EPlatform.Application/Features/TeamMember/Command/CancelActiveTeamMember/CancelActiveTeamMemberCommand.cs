namespace _4EPlatform.Application.Features.TeamMember.Command.CancelActiveTeamMember
{
    /// <summary>
    /// Command to cancel/reverse a previously activated substitute team member,
    /// restoring the original member and transferring back all permissions and newspapers.
    /// </summary>
    public class CancelActiveTeamMemberCommand : IRequest<Result<CancelActiveTeamMemberResponse>>
    {
        /// <summary>
        /// Initializes a new instance of the CancelActiveTeamMemberCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the substitute member to deactivate and optional note</param>
        public CancelActiveTeamMemberCommand(Guid caseId, CancelActiveTeamMemberRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; set; }

        /// <summary>
        /// Gets or sets the request containing the substitute member to cancel and optional note.
        /// </summary>
        public CancelActiveTeamMemberRequest Request { get; set; }
    }
}
