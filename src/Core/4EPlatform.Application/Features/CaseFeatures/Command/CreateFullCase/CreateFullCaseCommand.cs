using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.CreateFullCase
{
    public class CreateFullCaseCommand : IRequest<Result<CreateFullCaseResponse>>
    {
        public CreateFullCaseRequest Request { get; set; }

        public CreateFullCaseCommand(CreateFullCaseRequest request)
        {
            Request = request;
        }
    }
}
