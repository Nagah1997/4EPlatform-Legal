using MediatR;
using System;

namespace _4EPlatform.Application.Features.TeamMember.Command.ChangeTeamMember
{
    /// <summary>
    /// Command to change an existing team member to a new user while preserving permissions and role.
    /// Validates user authorization and creates a replacement member with the same configuration.
    /// </summary>
    public class ChangeTeamMemberCommand : IRequest<Result<ChangeTeamMemberResponse>>
    {
        /// <summary>
        /// Initializes a new instance of the ChangeTeamMemberCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the old member ID and new user ID</param>
        public ChangeTeamMemberCommand(Guid caseId, ChangeTeamMemberRquest request)
        {
                CaseId = caseId;
                Request = request;
        }
        
        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; internal set; }
        
        /// <summary>
        /// Gets or sets the request containing the old member ID and new user ID.
        /// </summary>
        public ChangeTeamMemberRquest Request { get; internal set; }
    }
}
