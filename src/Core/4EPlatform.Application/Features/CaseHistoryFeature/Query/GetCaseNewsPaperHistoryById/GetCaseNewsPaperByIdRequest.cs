namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById
{
    public class GetCaseNewsPaperByIdRequest
    {
        public Guid CaseNewsPaperId { get; set; }
     
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
