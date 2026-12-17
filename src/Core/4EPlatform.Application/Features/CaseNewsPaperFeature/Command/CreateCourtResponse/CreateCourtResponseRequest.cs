using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateCourtResponse;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateCourtResponse
{
    public class CreateCourtResponseRequest
    {
        public CreateCourtResponseRequestDto Dto { get; set; }

        public CreateCourtResponseRequest(CreateCourtResponseRequestDto dto)
        {
            Dto = dto;
        }


    }
}
