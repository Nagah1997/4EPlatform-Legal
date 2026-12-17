using MediatR;
using _4EPlatform.Domain;
using System;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetCaseNewsPapersForWithdraw
{
    public class GetCaseNewsPapersForWithdrawQuery : IRequest<Result<GetCaseNewsPapersForWithdrawResponse>>
    {
        public Guid CaseId { get; set; }

        public GetCaseNewsPapersForWithdrawQuery(Guid caseId)
        {
            CaseId = caseId;
        }
    }
}
