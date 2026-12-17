

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddContestImplementation
{
    public class AddContestImplementationCommand : IRequest<Result<AddContestImplementationResponse>>
    {
        public AddContestImplementationRequest Request { get; set; }

        public AddContestImplementationCommand(AddContestImplementationRequest request)
        {
            Request = request;
        }
    }
}
