namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal
{
    public class RequestNewsPaperRefferalDto
    {
        public Guid NewsPaperId { get; set; }

        public int ReferalPageNumber { get; set; } = 1;
        public int ReferalPageSize { get; set; } = 10;

    }
}
