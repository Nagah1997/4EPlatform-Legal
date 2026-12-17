using _4EPlatform.Application.Features.CaseStageFeaure.Command.AddContestImplementation;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.ClaimPerformance;
using _4EPlatform.Application.Features.NotClaimed.Command.RejectClaimed;

namespace _4EPlatform_Legal_API.Controllers.v1
{
    /// <summary>
    /// API Controller for managing execution stage actions (rejecting claims, contest implementations, performance claims).
    /// </summary>
    public class CaseStageExecutionController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Rejects a performance claim on an execution case stage.
        /// </summary>
        /// <param name="request">Rejection request payload and attachments.</param>
        /// <returns>Result of claim rejection.</returns>
        [HttpPost("RejectClaimed")]
        public async Task<Result<RejectClaimedResponse>> CreatePublicReferral([FromForm] RejectClaimedRequest request)
        {
            return await _mediator.Send(new RejectClaimedCommand(request));
        }
        /// <summary>
        /// Creates a contest implementation case stage based on source type,
        /// adding either a newspaper and referral (BOG) or a session.
        /// </summary>
        // اضافة منازعة تنفيذ
        [HttpPost("ContestImplementation")]
        public async Task<Result<AddContestImplementationResponse>> ContestImplementation([FromForm] AddContestImplementationRequest dto)
        {
            return await _mediator.Send(new AddContestImplementationCommand(dto));


        }

        /// <summary>
        /// Records a performance claim for a specific execution case stage.
        /// Adds a CaseReferral and a History entry.
        /// </summary>
        /// <param name="request">The request containing CaseStageId and optional Note.</param>
        /// <returns>A result indicating success or failure.</returns>
        [HttpPost("SubmitPerformanceClaim")]
        public async Task<Result<SubmitPerformanceClaimResponse>> SubmitPerformanceClaim([FromBody] SubmitPerformanceClaimRequest request)
        {
            return await _mediator.Send(new ClaimPerformanceCommand(request));
        }
    }
}
