namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;

public class UpdateRegulatoryDurationCommand : IRequest<Result<UpdateRegulatoryDurationResponse>>
{
    public UpdateRegulatoryDurationRequest Request { get; set; }

    public UpdateRegulatoryDurationCommand(UpdateRegulatoryDurationRequest request)
    {
        Request = request;
    }
}