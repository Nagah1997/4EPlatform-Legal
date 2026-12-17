using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;
using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.DeleteCaseDirection;
using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.UpdateCaseDirection;
using _4EPlatform.Application.Features.Settings.CaseDirections.Queries.GetCaseDirectionById;

namespace _4EPlatform_Legal_API.Controllers.v1.Settings;

/// <summary>
/// API Controller for managing case direction lookup settings.
/// </summary>
public class CaseDirectionController(IMediator _mediator) : BaseController
{
    /// <summary>
    /// Retrieves a single case direction by its unique identifier.
    /// </summary>
    [HttpGet("GetCaseDirectionById/{id:guid}")]
    public async Task<Result<GetCaseDirectionByIdResponse>> GetCaseDirectionById(Guid id)
        => await _mediator.Send(new GetCaseDirectionByIdQuery(new GetCaseDirectionByIdRequest { Id = id }));

    /// <summary>
    /// Creates a new case direction with the provided Arabic and English names.
    /// </summary>
    [HttpPost("AddCaseDirection")]
    public async Task<Result<AddCaseDirectionResponse>> AddCaseDirection(
        [FromBody] AddCaseDirectionRequest request)
        => await _mediator.Send(new AddCaseDirectionCommand(request));

    /// <summary>
    /// Updates an existing case direction. Seed records cannot be modified.
    /// </summary>
    [HttpPut("UpdateCaseDirection")]
    public async Task<Result<UpdateCaseDirectionResponse>> UpdateCaseDirection(
        [FromBody] UpdateCaseDirectionRequest request)
        => await _mediator.Send(new UpdateCaseDirectionCommand(request));

    /// <summary>
    /// Deletes a case direction by ID. Seed records cannot be deleted.
    /// </summary>
    [HttpDelete("DeleteCaseDirection/{id:guid}")]
    public async Task<Result<DeleteCaseDirectionResponse>> DeleteCaseDirection(Guid id)
        => await _mediator.Send(new DeleteCaseDirectionCommand(new DeleteCaseDirectionRequest { Id = id }));

}