using _4EPlatform.Application.Features.LookUps.RegulatoryDuration.Query.GetAll;
using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;
using _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.GetByRegulatoryDurationType;
using _4EPlatform.Domain;

namespace _4EPlatform_Legal_API.Controllers.v1.Settings;

/// <summary>
/// API Controller for managing regulatory duration lookup settings and legal deadlines.
/// </summary>
public class RegulatoryDurationController(IMediator _mediator) : BaseController
{
    /// <summary>
    /// Retrieves a regulatory duration record by its RegulatoryDurationType enum value.
    /// </summary>
    [HttpGet("GetByRegulatoryDurationType/{regulatoryDurationType}")]
    public async Task<Result<GetByRegulatoryDurationTypeResponse>> GetByRegulatoryDurationType(RegulatoryDurationType regulatoryDurationType)
        => await _mediator.Send(new GetByRegulatoryDurationTypeQuery(regulatoryDurationType));

    /// <summary>
    /// Retrieves all regulatory durations with optional RegulatoryDurationType filter.
    /// </summary>
    [HttpGet("GetAllRegulatoryDuration")]
    public async Task<Result<GetAllRegulatoryDurationResponse>> GetAllRegulatoryDuration([FromQuery] GetAllRegulatoryDurationRequest request)
        => await _mediator.Send(new GetAllRegulatoryDurationQuery(request));

    /// <summary>
    /// Updates the Arabic name, English name, and number of days for an existing regulatory duration.
    /// </summary>
    [HttpPut("UpdateRegulatoryDuration")]
    public async Task<Result<UpdateRegulatoryDurationResponse>> UpdateRegulatoryDuration([FromBody] UpdateRegulatoryDurationRequest request)
        => await _mediator.Send(new UpdateRegulatoryDurationCommand(request));
}