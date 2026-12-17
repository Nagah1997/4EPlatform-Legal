namespace _4EPlatform.Application.Features.Litigants.GetLitigants.Query
{
    public class GetLitigantsQuery : IRequest<Result<GetLitigantsResponse>>
    {
        public GetLitigantsRequest Request { get; set; }

        public GetLitigantsQuery(GetLitigantsRequest request)
        {
            Request = request;
        }
    }
}
