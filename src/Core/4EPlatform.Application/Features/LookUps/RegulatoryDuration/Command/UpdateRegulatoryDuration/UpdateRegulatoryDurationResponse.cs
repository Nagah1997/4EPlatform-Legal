namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Commands.UpdateRegulatoryDuration;

public class UpdateRegulatoryDurationResponse
{
    public UpdateRegulatoryDurationDTO Data { get; set; }
}
public class UpdateRegulatoryDurationDTO
{
    public Guid Id { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public decimal NumberOfDays { get; set; }
    public RegulatoryDurationType RegulatoryDurationType { get; set; }

}