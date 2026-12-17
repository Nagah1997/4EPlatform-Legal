using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.IsAuthorizeToWithdrawParper
{
    public class IsAuthorizeToWithdrawParperQuery : IRequest<Result<IsAuthorizeToWithdrawParperResponse>>
    {
        public IsAuthorizeToWithdrawParperRequest _request { get; set; }
        public IsAuthorizeToWithdrawParperQuery(IsAuthorizeToWithdrawParperRequest request)
        {
            _request = request;
        }
    }
}
