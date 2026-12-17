using _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;
using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;
using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.DeleteLawsuitType;
using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;
using _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.GetLawsuitTypeById;

namespace _4EPlatform.API.Controllers.Settings;

/// <summary>
/// API Controller for managing lawsuit type lookup settings.
/// </summary>
public class LawsuitTypeController(IMediator _mediator) : BaseController
{
  
    /// <summary>
    /// Retrieves a single lawsuit type by its ID.
    /// </summary>
    [HttpGet("GetLawsuitTypeById")]
    public async Task<Result<GetLawsuitTypeByIdResponse>> GetLawsuitTypeById([FromQuery] GetLawsuitTypeByIdRequest request)
        => await _mediator.Send(new GetLawsuitTypeByIdQuery(request));

    /// <summary>
    /// Creates a new lawsuit type with the provided Arabic and English names.
    /// </summary>
    [HttpPost("AddLawsuitType")]
    public async Task<Result<AddLawsuitTypeResponse>> AddLawsuitType([FromBody] AddLawsuitTypeRequest request)
        => await _mediator.Send(new AddLawsuitTypeCommand(request));

    /// <summary>
    /// Updates an existing lawsuit type identified by the ID in the request body.
    /// </summary>
    [HttpPut("UpdateLawsuitType")]
    public async Task<Result<UpdateLawsuitTypeResponse>> UpdateLawsuitType([FromBody] UpdateLawsuitTypeRequest request)
        => await _mediator.Send(new UpdateLawsuitTypeCommand(request));


    /// <summary>
    /// Deletes a lawsuit type by ID. Seeded system records cannot be deleted.
    /// </summary>
    [HttpDelete("DeleteLawsuitType")]
    public async Task<Result<DeleteLawsuitTypeResponse>> DeleteLawsuitType([FromQuery] DeleteLawsuitTypeRequest request)
        => await _mediator.Send(new DeleteLawsuitTypeCommand(request));

}