using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReturnCase
{
    public class ReturnCaseCommand : IRequest<Result<ReturnCaseResponse>>
    {
        public ReturnCaseRequest Request { get; set; }

        public ReturnCaseCommand(ReturnCaseRequest request)
        {
            Request = request;
        }
    }
}
