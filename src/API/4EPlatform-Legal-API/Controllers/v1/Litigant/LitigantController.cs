using _4EPlatform.Application.Features.Litigants.CreateLitigant.Command;
using _4EPlatform.Application.Features.Litigants.GetLitigants.Query;
using _4EPlatform.Application.Features.Litigants.Query.GetSettBureau;

namespace _4EPlatform_Legal_API.Controllers.v1.Litigant
{
    /// <summary>
    /// API Controller for managing litigants (parties involved in legal cases) and settlement bureau lookups.
    /// </summary>
    public class LitigantController : BaseController
    {
        private readonly IMediator _mediator;

        public LitigantController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Adds a new litigant party record.
        /// </summary>
        /// <param name="request">Litigant creation request payload.</param>
        /// <returns>Created litigant response details.</returns>
        [HttpPost("AddNewLitigant")]
        public async Task<Result<CreateLitigantResponse>> AddNewLitigant([FromBody] CreateLitigantRequest request)
        {
            return await _mediator.Send(new CreateLitigantCommand(request));
        }

        /// <summary>
        /// Retrieves paginated list of all litigants.
        /// </summary>
        /// <param name="request">Query search filters.</param>
        /// <returns>List of litigants.</returns>
        [HttpGet("GetAllLitigants")]
        public async Task<Result<GetLitigantsResponse>> GetAllLitigants([FromQuery] GetLitigantsRequest request)
        {
            return await _mediator.Send(new GetLitigantsQuery(request));
        }

        /// <summary>
        /// Retrieves settlement bureau lookup records.
        /// </summary>
        /// <returns>Settlement bureau details.</returns>
        [HttpGet("GetGetSettBureau")]
        public async Task<Result<GetSettBureauResponse>> GetGetSettBureau()
        {
            return await _mediator.Send(new GetSettBureauQuery());
        }
    }
}
