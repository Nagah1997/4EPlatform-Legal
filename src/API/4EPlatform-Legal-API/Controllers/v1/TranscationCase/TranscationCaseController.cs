using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Draft;
using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing;
using _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseCompletedData;
using _4EPlatform.Application.Features.TransactionCaseFeater.Query.GetCaseFollowUpData;

namespace _4EPlatform_Legal_API.Controllers.v1.TranscationCase
{

    /// <summary>
    /// API Controller for managing transaction case operations (passing, drafting, completed data, follow-up data).
    /// </summary>
    public class TranscationCaseController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Passing transaction case .
        /// </summary>
        /// <param>
        /// Contains case information, attachments, and related transaction data.
        /// </param>
        /// <returns>
        /// Returns the CaseId of the passing case.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
        
        [HttpPost("Passing")]
        public async Task<Result<PassingTranscationCaseResponse>> Passing([FromForm] PassingTranscationCaseRequest dto)

         => await _mediator.Send(new PassingTranscationCaseCommand(dto));

        /// <summary>
        /// Draft transaction case.
        /// </summary>
        /// <param>
        /// Contains case information, attachments, and related transaction data.
        /// </param>
        /// <returns>
        /// Returns the CaseId of the draft case.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
             
        [HttpPost("Draft")]
        public async Task<Result<DraftTranscationCaseResponse>> Draft([FromForm] DraftTranscationCaseRequest dto)

         => await _mediator.Send(new DraftTranscationCaseCommand(dto));
        /// <summary>
        /// Retrieves case completion data including transaction-related details
        /// and associated attachments enriched with lookup names.
        /// </summary>
        /// <returns>
        /// Returns case completion information with attachments.
        /// </returns>

        [HttpGet("CaseCompletedData/{caseId}")]
        public async Task<Result<GetCaseCompletedDataResponse>> GetCaseCompletedData(Guid caseId)

        => await _mediator.Send(new GetCaseCompletedDataQuery(caseId));
        /// <summary>
        /// Retrieves case FollowUp data including transaction-related details
        /// and associated attachments enriched with lookup names.
        /// </summary>
        /// <returns>
        /// Returns case FollowUp information with attachments.
        /// </returns>

        [HttpGet("CaseFollowUpData/{caseId}")]
        public async Task<Result<GetCaseFollowUpDataResponse>> GetCaseFollowUpData(Guid caseId)

        => await _mediator.Send(new GetCaseFollowUpDataQuery(caseId));
    }

}
