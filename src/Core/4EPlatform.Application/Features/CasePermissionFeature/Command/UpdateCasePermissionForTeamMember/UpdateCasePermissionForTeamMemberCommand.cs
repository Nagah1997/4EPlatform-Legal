using MediatR;
using System;
using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CasePermissionFeature.Command.UpdateCasePermissionForTeamMember
{
    /// <summary>
    /// Command to update the action permissions for a specific team member in a case.
    /// Replaces all existing permissions with the new set provided.
    /// </summary>
    public class UpdateCasePermissionForTeamMemberCommand : IRequest<Result<UpdateCasePermissionForTeamMemberResponse>>
    {
        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; set; }
        
        /// <summary>
        /// Gets or sets the request containing the team member ID and new permission IDs.
        /// </summary>
        public UpdateCasePermissionForTeamMemberRequest Request { get; set; }

        /// <summary>
        /// Initializes a new instance of the UpdateCasePermissionForTeamMemberCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the team member ID and new permission IDs</param>
        public UpdateCasePermissionForTeamMemberCommand(Guid caseId, UpdateCasePermissionForTeamMemberRequest request)
        {
            CaseId = caseId;
            Request = request;
        }
    }
}
