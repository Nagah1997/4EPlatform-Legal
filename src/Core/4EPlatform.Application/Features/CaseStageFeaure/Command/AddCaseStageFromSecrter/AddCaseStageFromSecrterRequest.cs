using _4EPlatform.Application.Features.CaseStageFeaure.DTO;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddCaseStageFromSecrter
{
    public class AddCaseStageFromSecrterRequest
    {
        public AddCaseStageFromSecrterDTO addCaseStageFromSecrterDTO { get; set; } = new();

        public AddCaseStageFromSecrterRequest(AddCaseStageFromSecrterDTO addCaseStageFromSecrterDTO)
        {
            this.addCaseStageFromSecrterDTO = addCaseStageFromSecrterDTO;
        }

    }
}
