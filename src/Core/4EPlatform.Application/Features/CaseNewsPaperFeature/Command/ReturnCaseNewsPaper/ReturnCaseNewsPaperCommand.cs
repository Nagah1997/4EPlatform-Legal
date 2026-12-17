using MediatR;
using System;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.ReturnCaseNewsPaper
{
    public class ReturnCaseNewsPaperCommand : IRequest<Result<ReturnCaseNewsPaperResponse>>
    {
        public ReturnCaseNewsPaperCommand(Guid caseId, ReturnCaseNewsPaperRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        public Guid CaseId { get; set; }
        public ReturnCaseNewsPaperRequest Request { get; set; }
    }
}
