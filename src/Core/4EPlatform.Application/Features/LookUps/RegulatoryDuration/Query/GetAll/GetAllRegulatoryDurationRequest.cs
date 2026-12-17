namespace _4EPlatform.Application.Features.LookUps.RegulatoryDuration.Query.GetAll
{
    public class GetAllRegulatoryDurationRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public RegulatoryDurationType? RegulatoryDurationType { get; set; }
    }
}
