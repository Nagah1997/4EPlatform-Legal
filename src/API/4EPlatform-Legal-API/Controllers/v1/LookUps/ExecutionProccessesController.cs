using _4EPlatform.Application.Features.LookUps.ExecutionProccesses.Query.GetAll;


namespace _4EPlatform_Legal_API.Controllers.v1.LookUps
{

    /// <summary>
    /// API Controller for retrieving execution process lookup definitions.
    /// </summary>
    public class ExecutionProccessesController : BaseController
    {
        private IMediator _mediator;

        public ExecutionProccessesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all execution processes lookup records.
        /// </summary>
        /// <param name="requestdto">Search query options.</param>
        /// <returns>List of execution processes.</returns>
        [HttpGet("GetAllExecutionProccesses")]
        public async Task<Result<GetAllExecutionProccessesResponse>> GetAllExecutionProccesses([FromQuery] GetAllExecutionProccessesRequest requestdto)
        {
            return await _mediator.Send(new GetAllExecutionProccessesQuery(requestdto));
        }
    }
}

