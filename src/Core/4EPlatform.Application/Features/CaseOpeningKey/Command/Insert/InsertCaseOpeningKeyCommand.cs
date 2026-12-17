
namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Insert
{
    public class InsertCaseOpeningKeyCommand : IRequest<Result<InsertCaseOpeningKeyRespnse>>
    {
        public InsertCaseOpeningKeyRequest Request { get; set; }

        public InsertCaseOpeningKeyCommand(InsertCaseOpeningKeyRequest request)
        {
            Request = request;
        }
    }
}
