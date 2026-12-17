namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperById
{
    public class GetNewsPaperByIdQuery : IRequest<Result<GetNewsPaperByIdResponse>>
    {
        public GetNewsPaperByIdRequest Request { get; set; }

        public GetNewsPaperByIdQuery(GetNewsPaperByIdRequest getNewsPaperDtoRequest)
        {
            Request = getNewsPaperDtoRequest;
        }
    }
}
