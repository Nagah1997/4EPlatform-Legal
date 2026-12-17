

using _4EPlatform.Application.Features.CaseOpeningKey.Command.Delete;
using _4EPlatform.Application.Features.CaseOpeningKey.Command.Insert;
using _4EPlatform.Application.Features.CaseOpeningKey.Query.GetAll;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseOpeningKey
{
  
    /// <summary>
    /// API Controller for managing opening keys associated with legal cases.
    /// </summary>
    public class CaseOpeningKeyController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Adds or updates opening keys for a specific case.
        /// 
        /// This endpoint:
        /// - Links new opening keys to the case.
        /// - Removes unselected keys using soft delete.
        /// - Keeps existing valid keys unchanged.
        /// </summary>
        [HttpPost]
        public async Task<Result<InsertCaseOpeningKeyRespnse>> Post(
                [FromBody] InsertCaseOpeningKeyRequest request)
                => await _mediator.Send(new InsertCaseOpeningKeyCommand(request));
        /// <summary>
        /// Deletes selected opening keys for a case by marking them as deleted.
        /// </summary>
        [HttpDelete]
        public async Task<Result<DeleteCaseOpeningKeyResponse>> Delete(
                [FromBody] DeleteCaseOpeningKeyRequest request)
                => await _mediator.Send(new DeleteCaseOpeningKeyCommand(request));
        /// <summary>
        /// Retrieves paginated opening keys for a case with additional data from external service.
        /// </summary>
        [HttpGet("{Id}")]
        public async Task<Result<GetAllCaseOpeningKeyResponse>> Get(Guid Id,
                [FromQuery] GetAllCaseOpeningKeyRequest request)
        {
            request.Id = Id;
            return await _mediator.Send(new GetAllCaseOpeningKeyQuery(request));
        }

    }
}
