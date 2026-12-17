
namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseSecretLevel
{
    public class EditCaseSecretLevelCommand : IRequest<Result<EditCaseSecretLevelResponse>>
    {
        public EditCaseSecretLevelRequest Request { get; set; }

        public EditCaseSecretLevelCommand(EditCaseSecretLevelRequest request)
        {
            Request = request;
        }
    }
}
