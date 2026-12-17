using MediatR;
using System;

namespace _4EPlatform.Application.Features.TeamMember.Command.ActiveTeamMember
{
    /// <summary>
    /// Command to exclude an active team member and activate their substitute representative.
    /// Validates user authorization and ensures proper member replacement workflow.
    /// </summary>
    public class ActiveTeamMemberCommand : IRequest<Result<ActiveTeamMemberResponse>>
    {
        /// <summary>
        /// Initializes a new instance of the ExclusionTeamMemberCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="rquset">Request containing the member to exclude and optional note</param>
        public ActiveTeamMemberCommand(Guid caseId, ActiveTeamMemberRquset rquset)
        {
            CaseId = caseId;
            Rquset = rquset;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; set; }

        /// <summary>
        /// Gets or sets the request containing the member to exclude and optional note.
        /// </summary>
       public ActiveTeamMemberRquset Rquset { get; set; }

    }

 
}
