using _4EPlatform.Application.Features.LookUps.CourtAreaFeature;
using _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId;
using _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Delete;
using _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Update;
using _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll;
using _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetById;



namespace _4EPlatform_Legal_API.Controllers.v1.CourtArea
{
    /// <summary>
    /// API Controller for managing court area lookup records.
    /// </summary>
    public class CourtAreaController : BaseController
    {
        private IMediator _mediator;

        public CourtAreaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves court areas associated with a specific court type id.
        /// </summary>
        /// <param name="CourtTypeId">The court type unique identifier.</param>
        /// <param name="requestdto">Query parameters.</param>
        /// <returns>List of matching court areas.</returns>
        [HttpGet("GetCourtAreaByCourtTypeId/{CourtTypeId}")]
        public async Task<Result<GetCourtAreaByCourtTypeIdResponse>> GetCourtAreaByCourtTypeId(Guid CourtTypeId, [FromQuery] GetCourtAreaByCourtTypeIdRequest requestdto)
        {
            return await _mediator.Send(new GetCourtAreaByCourtTypeIdQuery(CourtTypeId, requestdto));
        }

        /// <summary>
        /// Retrieves a single court area by its id.
        /// </summary>
        /// <param name="CourtAreaId">The court area unique identifier.</param>
        /// <param name="requestdto">Query parameters.</param>
        /// <returns>Court area details.</returns>
        [HttpGet("GetCourtAreaById/{CourtAreaId}")]
        public async Task<Result<GetCourtAreaByIdResponse>> GetCourtAreaById(Guid CourtAreaId, [FromQuery] GetCourtAreaByIdRequest requestdto)
        {
            return await _mediator.Send(new GetCourtAreaByIdQuery(CourtAreaId, requestdto));
        }

        /// <summary>
        /// Inserts a new court area record.
        /// </summary>
        /// <param name="DTO">Court area creation payload.</param>
        /// <returns>Insertion result.</returns>
        [HttpPost("InsertCourtArea")]
        public async Task<Result<InsertCourtAreaResponse>> InsertCourtArea([FromBody] InsertCourtAreaRequest DTO)
          => await _mediator.Send(new InsertCourtAreaCommand(DTO));

        /// <summary>
        /// Retrieves paginated list of all court areas.
        /// </summary>
        /// <param name="requestdto">Search and pagination options.</param>
        /// <returns>List of court areas.</returns>
        [HttpGet("GetCourtArea")]
        public async Task<Result<GetAllCourtAreaResponse>> GetAllCourtArea([FromQuery] GetAllCourtAreaRequest requestdto)
            => await _mediator.Send(new GetAllCourtAreaQuery(requestdto));

        /// <summary>
        /// Updates an existing court area record.
        /// </summary>
        /// <param name="Id">The court area id to update.</param>
        /// <param name="DTO">The updated court area data.</param>
        /// <returns>Update result.</returns>
        [HttpPut("UpdateCourtArea")]
        public async Task<Result<UpdateCourtAreaResponse>> UpdateCourtArea(Guid Id, [FromBody] UpdateCourtAreaRequest DTO)
            => await _mediator.Send(new UpdateCourtAreaCommand(Id, DTO));

        /// <summary>
        /// Deletes a court area record by id.
        /// </summary>
        /// <param name="Id">The court area id to delete.</param>
        /// <returns>Delete operation result.</returns>
        [HttpDelete("Delete/{Id}")]
        public async Task<Result<DeleteCourtAreaResponse>> Delete(Guid Id)
          => await _mediator.Send(new DeleteCourtAreaCommand(Id));
    }
}
