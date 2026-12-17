namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId
{
    public class GetCaseHistoryByCaseIdResponse : ResponsePagination
    {
        public List<GetCaseHistoryByCaseIdDto> GetCaseHistoryByCaseIdDtos { get; set; } 
    }
}
