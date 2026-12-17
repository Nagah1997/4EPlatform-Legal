namespace _4EPlatform.Application.Features.LookUps.RegulatoryDuration.Query.GetAll
{
    public class GetAllRegulatoryDurationResponse : ResponsePagination
    {
        public List<GetAllRegulatoryDurationTypeDTO>? Data { get; set; }
    }
}
public class GetAllRegulatoryDurationTypeDTO
{
    public Guid Id { get; set; }
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public decimal NumberOfDays { get; set; }
    public RegulatoryDurationType RegulatoryDurationType { get; set; }
    public DateTime CreateOn { get; set; } = DateTime.Now;
}
