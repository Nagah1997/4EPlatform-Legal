namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId
{
    public class GetAllAttachementBySessionReportIdQuery : IRequest<Result<GetAllAttachementBySessionReportIdResponse>>
    {
        public GetAllAttachementBySessionReportIdRequest Request { get; set; }

        public GetAllAttachementBySessionReportIdQuery( GetAllAttachementBySessionReportIdRequest request)
        {
            Request = request;
        }

    }
}
