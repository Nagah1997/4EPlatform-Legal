using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.IsAuthorizeToWithdrawParper
{
    public class IsAuthorizeToWithdrawParperRequest
    {
        public Guid CaseNewsPaperId { get; set; }
        public Guid CaseId { get; set; }
    }
}
