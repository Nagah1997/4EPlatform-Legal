namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateCourtResponse
{
    public class CreateCourtResponseRequestDto
    {
        public string Note { get; set; }
        public IFormFile File { get; set; }
        public bool IsChangeRequestType { get; set; }
        public Guid CaseId { get; set; }

        public Guid CaseStageId { get; set; }

    }
}
