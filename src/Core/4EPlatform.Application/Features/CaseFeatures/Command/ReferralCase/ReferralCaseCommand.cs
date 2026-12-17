using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase
{
    public class ReferralCaseCommand : IRequest<Result<ReferralCaseResponse>>
    {
        public ReferralCaseRequest Request { get; set; }

        public ReferralCaseCommand(ReferralCaseRequest request)
        {
            Request = request;
        }
    }
}
