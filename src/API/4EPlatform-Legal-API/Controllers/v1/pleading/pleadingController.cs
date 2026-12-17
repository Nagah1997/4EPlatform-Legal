
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllArchivepleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllCommingpleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllInProgresspleading;
using _4EPlatform.Application.Features.pleadingFeatures.Query.GetAllpleading;


namespace _4EPlatform_Legal_API.Controllers.v1.pleading
{
    /// <summary>
    /// API Controller for managing pleading stage lists (incoming, in-progress, archived pleadings).
    /// </summary>
    public class pleadingController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves a paginated list of incoming pleadings.
        /// </summary>
        /// <param name="dto">Query parameters for incoming pleadings.</param>
        /// <returns>List of incoming pleadings.</returns>
        [HttpGet("Incoming")]
        public async Task<Result<GetAllpleadingCommingResponse>> GetAllIncomingpleading([FromQuery] GetAllpleadingCommingRequest dto)
        {
            return await _mediator.Send(new GetAllpleadingCommingQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of in-progress pleadings.
        /// </summary>
        /// <param name="dto">Query parameters for in-progress pleadings.</param>
        /// <returns>List of in-progress pleadings.</returns>
        [HttpGet("InProgress")]
        public async Task<Result<GetAllInProgresspleadingResponse>> GetAllInProgresspleading([FromQuery] GetAllInProgresspleadingRequest dto)
        {
            return await _mediator.Send(new GetAllInProgresspleadingQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of archived pleadings.
        /// </summary>
        /// <param name="dto">Query parameters for archived pleadings.</param>
        /// <returns>List of archived pleadings.</returns>
        [HttpGet("InArchive")]
        public async Task<Result<GetAllArchivepleadingResponse>> GetAllArchivepleading([FromQuery] GetAllArchivepleadingRequest dto)
        {
            return await _mediator.Send(new GetAllArchivepleadingQuery { Request = dto });
        }
    }
}
