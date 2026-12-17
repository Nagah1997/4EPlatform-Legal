namespace _4EPlatform.Application.Features.Settings.RegulatoryDurations.Queries.GetByRegulatoryDurationType;

public class GetByRegulatoryDurationTypeResponse
{
    public GetByRegulatoryDurationTypeDTO Data { get; set; }
}
public class GetByRegulatoryDurationTypeDTO
{
    public Guid Id { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public decimal NumberOfDays { get; set; }
    public RegulatoryDurationType RegulatoryDurationType { get; set; }
}