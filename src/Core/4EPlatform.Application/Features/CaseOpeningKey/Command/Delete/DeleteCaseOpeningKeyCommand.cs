

namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Delete
{
    public class DeleteCaseOpeningKeyCommand : IRequest<Result<DeleteCaseOpeningKeyResponse>>
    {
        public DeleteCaseOpeningKeyRequest Request { get; set; }

        public DeleteCaseOpeningKeyCommand(DeleteCaseOpeningKeyRequest request)
        {
            Request = request;
        }
    }
}
