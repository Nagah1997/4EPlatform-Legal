namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;

public class UpdateRegulatoryDurationRequest
{
    public Guid Id { get; set; }
    [PreventInjection(allowNewLines: true)]

    public string? NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]

    public string? NameEn { get; set; }
    public decimal NumberOfDays { get; set; }
}