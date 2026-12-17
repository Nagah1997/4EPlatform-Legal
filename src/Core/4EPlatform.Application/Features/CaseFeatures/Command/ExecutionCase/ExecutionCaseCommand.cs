

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ExecutionCase
{
    public class ExecutionCaseCommand : IRequest<Result<ExecutionCaseResponse>>
    {
        public ExecutionCaseRequest Request { get; set; }

        public ExecutionCaseCommand(ExecutionCaseRequest request)
        {
            Request = request;
        }
    
    }
}
