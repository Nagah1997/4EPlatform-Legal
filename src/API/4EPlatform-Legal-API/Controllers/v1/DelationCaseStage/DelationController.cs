using _4EPlatform.Application.Features.CaseStageFeaure.Command.ResumptionFlow;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.TheProcessHasNotResumed;

namespace _4EPlatform_Legal_API.Controllers.v1.Delation
{
    /// <summary>
    /// API Controller for managing delation (resumption / non-resumption) of legal case stage flows.
    /// </summary>
    public class DelationController : BaseController
    {
        private IMediator _mediator;

        public DelationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Updates the case when the legal process has not resumed and resets team member progress accordingly.
        /// </summary>
        /// <param name="request">Contains the case stage identifier required to update the process state.</param>
        /// <returns>Returns success response after updating the case status and team members progress.</returns>

        [HttpPut("TheProcessHasNotResumed")]
        public async Task<Result<TheProcessHasNotResumedResponse>> TheProcessHasNotResumed([FromQuery] TheProcessHasNotResumedRequest request)
        {
            return await _mediator.Send(new TheProcessHasNotResumedCommand(request));
        }

        /// <summary>
        /// updates the case when the legal process has resumed and resets team member progress accordingly.
        /// <paramf name="request"/> Contains the case stage identifier required to update the process state.</paramf>
        /// returns>Returns success response after updating the case status and team members progress.</returns>
        [HttpPut("ResumptionFlow")]
        public async Task<Result<ResumptionFlowResponse>> ResumptionFlow([FromForm] ResumptionFlowRequest request)
        {
            return await _mediator.Send(new ResumptionFlowCommand(request));

        }


    }

}


