namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardRequestDto
    {
        public Guid? CaseID { get; set; }

        public SourceType sourceType { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;

    }
}
