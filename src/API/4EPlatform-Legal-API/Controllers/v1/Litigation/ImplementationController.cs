using _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllArchiveImplementation;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllCommingImplementation;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllInProgressImplementation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _4EPlatform_Legal_API.Controllers.v1.Litigation
{
   
    /// <summary>
    /// API Controller for managing litigation implementation stages (incoming, in-progress, archived implementations).
    /// </summary>
    public class ImplementationController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Retrieves a paginated list of incoming implementation cases.
        /// </summary>
        /// <param name="dto">Query parameters for incoming implementations.</param>
        /// <returns>List of incoming implementations.</returns>
        [HttpGet("Incoming")]
        public async Task<Result<GetAllImplementationCommingResponse>> GetAllIncomingStudies([FromQuery] GetAllImplementationCommingRequest dto)
        {
            return await _mediator.Send(new GetAllImplementationCommingQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of in-progress implementation cases.
        /// </summary>
        /// <param name="dto">Query parameters for in-progress implementations.</param>
        /// <returns>List of in-progress implementations.</returns>
        [HttpGet("InProgress")]
        public async Task<Result<GetAllInProgressImplementationResponse>> GetAllInProgressLitigation([FromQuery] GetAllInProgressImplementationRequest dto)
        {
            return await _mediator.Send(new GetAllInProgressImplementationQuery { Request = dto });
        }

        /// <summary>
        /// Retrieves a paginated list of archived implementation cases.
        /// </summary>
        /// <param name="dto">Query parameters for archived implementations.</param>
        /// <returns>List of archived implementations.</returns>
        [HttpGet("InArchive")]
        public async Task<Result<GetAllArchiveImplementationResponse>> GetAllArchiveLitigation([FromQuery] GetAllArchiveImplementationRequest dto)
        {
            return await _mediator.Send(new GetAllArchiveImplementationQuery { Request = dto });
        }
    }
}
