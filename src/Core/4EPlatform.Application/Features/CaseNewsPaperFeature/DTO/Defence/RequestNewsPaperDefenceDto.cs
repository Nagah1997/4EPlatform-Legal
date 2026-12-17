namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Defence
{
    public class RequestNewsPaperDefenceDto
    {
        public Guid NewsPaperId { get; set; }
        public int ReferalPageNumber { get; set; } = 1;
        public int ReferalPageSize { get; set; } = 10;


    }
}
