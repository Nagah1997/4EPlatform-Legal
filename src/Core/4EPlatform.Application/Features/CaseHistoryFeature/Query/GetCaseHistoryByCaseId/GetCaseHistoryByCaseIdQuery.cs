using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId
{
    public class GetCaseHistoryByCaseIdQuery : IRequest<Result<GetCaseHistoryByCaseIdResponse>>
    {
        public GetCaseHistoryByCaseIdRequest Request { get; set; }
        public GetCaseHistoryByCaseIdQuery(GetCaseHistoryByCaseIdRequest request)
        {
            Request = request;
        }
    }
}
