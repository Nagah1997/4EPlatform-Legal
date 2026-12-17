using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Delete;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Insert;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetById;

namespace _4EPlatform_Legal_API.Controllers.v1.CourtTypes
{
    /// <summary>
    /// API Controller for managing court type lookup definitions.
    /// </summary>
    public class CourtTypeController : BaseController
    {
        private IMediator _mediator;

        public CourtTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Inserts a new court type record.
        /// </summary>
        /// <param name="DTO">Court type creation payload.</param>
        /// <returns>Insertion result.</returns>
        [HttpPost("InsertCourtType")]
        public async Task<Result<InsertCourtTypeResponse>> InsertCourtType([FromBody] InsertCourtTypeRequest DTO)
          => await _mediator.Send(new InsertCourtTypeCommand(DTO));

        /// <summary>
        /// Retrieves all court type lookup records.
        /// </summary>
        /// <param name="requestdto">Search query options.</param>
        /// <returns>List of court types.</returns>
        [HttpGet("GetAllCourtType")]
        public async Task<Result<GetAllCourtTypeResponse>> GetAllCourtType([FromQuery] GetAllCourtTypeRequest requestdto)
             => await _mediator.Send(new GetAllCourtTypeQuery(requestdto));

        /// <summary>
        /// Retrieves a court type by its identifier.
        /// </summary>
        /// <param name="Id">The court type unique identifier.</param>
        /// <param name="requestdto">Query parameters.</param>
        /// <returns>Court type details.</returns>
        [HttpGet("GetCourtTypeById/{Id}")]
        public async Task<Result<GetCourtTypeByIdResponse>> GetCourtTypeById(Guid Id, [FromQuery] GetCourtTypeByIdRequest requestdto)
        {
            return await _mediator.Send(new GetCourtTypeByIdQuery(Id, requestdto));
        }

        /// <summary>
        /// Updates an existing court type record.
        /// </summary>
        /// <param name="Id">The court type unique identifier.</param>
        /// <param name="DTO">The updated court type data.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateCourtType")]
        public async Task<Result<UpdateCourtTypeResponse>> UpdateCourtType(Guid Id, [FromBody] UpdateCourtTypeRequest DTO)
       => await _mediator.Send(new UpdateCourtTypeCommand(Id, DTO));

        /// <summary>
        /// Deletes a court type by its identifier.
        /// </summary>
        /// <param name="Id">The court type unique identifier.</param>
        /// <returns>Delete result.</returns>
        [HttpDelete("Delete/{Id}")]
        public async Task<Result<DeleteCourtTypeResponse>> Delete(Guid Id)
           => await _mediator.Send(new DeleteCourtTypeCommand(Id));
    }

}


