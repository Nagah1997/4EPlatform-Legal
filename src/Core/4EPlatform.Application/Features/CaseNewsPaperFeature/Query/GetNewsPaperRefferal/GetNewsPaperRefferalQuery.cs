using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperRefferal
{
    public class GetNewsPaperRefferalQuery : IRequest<Result<GetNewsPaperRefferalResponse>>
    {
        public RequestNewsPaperRefferalDto _request { get; set; }
        public GetNewsPaperRefferalQuery(RequestNewsPaperRefferalDto request)
        {
            _request = request;
        }
    }
}
