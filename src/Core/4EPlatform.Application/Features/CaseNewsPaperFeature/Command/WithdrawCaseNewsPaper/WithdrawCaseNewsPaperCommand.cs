using _4EPlatform.Domain;
using MediatR;
using System;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.WithdrawCaseNewsPaper
{
    public class WithdrawCaseNewsPaperCommand : IRequest<Result<WithdrawCaseNewsPaperResponse>>
    {
        public WithdrawCaseNewsPaperCommand(Guid caseId, WithdrawCaseNewsPaperRequest request)
        {
            CaseId = caseId;
            Request = request;
        }

        public Guid CaseId { get; set; }
        public WithdrawCaseNewsPaperRequest Request { get; set; }
    }
}
