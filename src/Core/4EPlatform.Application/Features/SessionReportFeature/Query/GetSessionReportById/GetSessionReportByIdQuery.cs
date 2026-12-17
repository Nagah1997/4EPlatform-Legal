namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById
{
    public class GetSessionReportByIdQuery : IRequest<Result<GetSessionReportByIdResponse>>
    {
        public GetSessionReportByIdRequest Request { get; set; }

        public GetSessionReportByIdQuery( GetSessionReportByIdRequest request)
        {
            Request = request;
        }

    }
}
