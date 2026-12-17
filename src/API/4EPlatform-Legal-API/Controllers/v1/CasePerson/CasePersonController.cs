using _4EPlatform.Application.Features.CaseFeature.Command.UpdateCasePerson;
using _4EPlatform.Application.Features.CaseFeature.Query.GetCasePerson;

namespace _4EPlatform_Legal_API.Controllers.v1.CasePerson
{
   
    /// <summary>
    /// API Controller for managing personnel (litigants, representatives, dynamic persons) attached to a legal case.
    /// </summary>
    public class CasePersonController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves case person details by case identifier.
        /// </summary>
        /// <param name="dto">The request containing case id.</param>
        /// <returns>Case person information.</returns>
        [HttpGet("GetCasePerson")]
        public async Task<Result<GetCasePersonResponse>> CreateLegalTeamFormation([FromQuery] GetCasePersonRequest dto)
        {
            return await _mediator.Send(new GetCasePersonQuery(dto));
        }

        /// <summary>
        /// Updates case person information for a specific case.
        /// </summary>
        /// <param name="dto">The updated case person details.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateCasePerson")]
        public async Task<Result<UpdateCasePersonResponse>> UpdateLegalTeamFormation([FromBody] UpdateCasePersonRequest dto)
        {
            return await _mediator.Send(new UpdateCasePersonCommand(dto));
        }
    }
}
