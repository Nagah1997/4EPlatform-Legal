using _4EPlatform.Application.Features.CaseStageSession.Command.AddSessionForDeletedStage;
using _4EPlatform.Application.Features.CaseStageSession.Command.Remove;
using _4EPlatform.Application.Features.CaseStageSession.Command.UpdateTime;

namespace _4EPlatform_Legal_API.Controllers.v1.Session
{

    /// <summary>
    /// API Controller for managing court session schedules, session updates, and session removals.
    /// </summary>
    public class SessionController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Adds a new session for a deleted case stage after reopening the stage for processing.
        /// </summary>
        [HttpPost("AddSessionForDeletedStage")]
        public async Task<Result<AddSessionForDeletedStageResponse>> AddSessionForDeletedStage([FromForm] AddSessionForDeletedStageRequest dto)
        {
            return await _mediator.Send(new AddSessionForDeletedStageCommand { Request = dto });
        }

        /// <summary>
        /// Updates the scheduled date and time for a case stage session.
        /// </summary>
        /// <param name="Dto">Session time update payload.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateCaseStageSessionTime")]
        public async Task<Result<UpdateCaseStageSessionTimeResponse>> Update(UpdateCaseStageSessionTimeRequest Dto)
        {
            return await _mediator.Send(new UpdateCaseStageSessionTimeCommand { Request = Dto });
        }

        /// <summary>
        /// Removes a case stage session by session identifier.
        /// </summary>
        /// <param name="SessionId">Session unique identifier.</param>
        /// <returns>Removal operation result.</returns>
        [HttpDelete("RemoveCaseStageSession/{SessionId}")]
        public async Task<Result<RemoveCaseStageSessionResponse>> Remove(Guid SessionId)
        {
            return await _mediator.Send(new RemoveCaseStageSessionCommand { SessionId = SessionId });
        }
    }
}
