using _4EPlatform.Application.Features.CaseStageFeaure.DTO;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddCaseStageFromSecrter
{
    public class AddCaseStageFromSecrterCommand : IRequest<Result<AddCaseStageFromSecrterResponse>>
    {
        public AddCaseStageFromSecrterCommand(AddCaseStageFromSecrterDTO addCaseStageFromSecrterRequest)
        {
            this.addCaseStageFromSecrterRequest = addCaseStageFromSecrterRequest;
        }

        public AddCaseStageFromSecrterDTO addCaseStageFromSecrterRequest { get; set; }
    }
}
