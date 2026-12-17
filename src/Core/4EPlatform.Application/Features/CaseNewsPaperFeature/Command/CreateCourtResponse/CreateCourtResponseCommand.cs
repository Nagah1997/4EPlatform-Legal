
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreateCourtResponse;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateCourtResponse
{
    public class CreateCourtResponseCommand : IRequest<Result<CreateCourtResponseRsponse>>
    {
        public CreateCourtResponseRequestDto _request { get; set; }
        public CreateCourtResponseCommand(CreateCourtResponseRequestDto request)
        {
            _request = request;
        }
    }
}
