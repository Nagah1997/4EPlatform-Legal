using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateNewsPaperPreviosVersion;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperPreviosVersion
{
    public class CreateNewsPaperPreviosVersionRequest
    {
        public CreateNewsPaperPreviosVersionDto Dto { get; set; }

        public CreateNewsPaperPreviosVersionRequest(CreateNewsPaperPreviosVersionDto dto)
        {
            Dto = dto;
        }

    }
}
