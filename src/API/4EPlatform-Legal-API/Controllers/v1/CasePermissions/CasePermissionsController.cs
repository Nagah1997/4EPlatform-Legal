using _4EPlatform.Application.Features.CasePermissionFeature.Command.UpdateCasePermissionForTeamMember;
using _4EPlatform.Application.Features.CasePermissions.Query.GetActionPermissionIds;


namespace _4EPlatform_Legal_API.Controllers.v1.CasePermissions
{
    /// <summary>
    /// API Controller for managing granular action permissions assigned to legal team members on cases.
    /// </summary>
    public class CasePermissionsController : BaseController
    {
        private IMediator _mediator;

        public CasePermissionsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves the list of active action permission IDs for a specific user on a case.
        /// </summary>
        /// <param name="requestdto">The query parameters containing case id and user id.</param>
        /// <returns>List of granted action permission IDs.</returns>
        [HttpGet("GetActionPermissionIds")]
        public async Task<Result<GetActionPermissionIdsResponse>> GetActionPermissionIds([FromQuery] GetActionPermissionIdsRequest requestdto)
        {
            return await _mediator.Send(new GetActionPermissionIdsQuery(requestdto));
        }


        /// <summary>
        /// Updates the action permissions for a specific team member in a case.
        /// Replaces all existing permissions with the new set provided.
        /// </summary>
        /// <param name="CaseId">The unique identifier of the case</param>
        /// <param name="request">Request containing the team member ID and new permission IDs</param>
        /// <returns>Result indicating success or failure of the operation</returns>
        [HttpPut("UpdateCasePermissionForTeamMember/{CaseId}")]
        public async Task<Result<UpdateCasePermissionForTeamMemberResponse>> UpdateCasePermissionForTeamMember(Guid CaseId, [FromBody] UpdateCasePermissionForTeamMemberRequest request)
        {
            var result = await _mediator.Send(new UpdateCasePermissionForTeamMemberCommand(CaseId, request));
            return result;
        }
    }
}
