using _4EPlatform.Domain;
using Azure;

namespace _4EPlatform.Application.Features.TeamMember.Command.UpdateWeightTeamMember
{
    /// <summary>
    /// Command to update the weight distribution for team members in a case.
    /// Validates that the total weight does not exceed 100% and updates member weights accordingly.
    /// </summary>
    public class UpdateWeightTeamMemberCommand : IRequest<Result<UpdateWeightTeamMemberResponse>>
    {
        /// <summary>
        /// Initializes a new instance of the UpdateWeightTeamMemberCommand class.
        /// </summary>
        /// <param name="caseId">The unique identifier of the case</param>
        /// <param name="request">Request containing team member weights</param>
        public UpdateWeightTeamMemberCommand(Guid caseId, UpdateWeightTeamMemberRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        /// <summary>
        /// Gets or sets the unique identifier of the case.
        /// </summary>
        public Guid CaseId { get; set; }
        
        /// <summary>
        /// Gets or sets the request containing team member weights.
        /// </summary>
        public UpdateWeightTeamMemberRequest Request { get; set; }
    }
   
}

