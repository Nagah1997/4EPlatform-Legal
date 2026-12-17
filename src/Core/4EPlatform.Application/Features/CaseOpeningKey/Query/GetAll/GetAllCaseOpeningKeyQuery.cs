
namespace _4EPlatform.Application.Features.CaseOpeningKey.Query.GetAll
{
    public class GetAllCaseOpeningKeyQuery : IRequest<Result<GetAllCaseOpeningKeyResponse>>
    {
        public GetAllCaseOpeningKeyQuery(GetAllCaseOpeningKeyRequest request)
        {
         
            Request = request;
        }

       
        public GetAllCaseOpeningKeyRequest Request { get; set; }
    }
}
