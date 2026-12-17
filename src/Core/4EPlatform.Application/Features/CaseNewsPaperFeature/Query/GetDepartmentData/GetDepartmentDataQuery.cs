namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Query.GetDepartmentData
{
    public class GetDepartmentDataQuery : IRequest<Result<GetDepartmentDataResponse>>
    {
        public GetDepartmentDataQuery(GetDepartmentDataRequest request)
        {
            Request = request;
        }

        public GetDepartmentDataRequest Request { get; set; }

    }
}
