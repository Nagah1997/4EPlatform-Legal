using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById
{
   public  class GetCaseNewsPaperHistoryByIdResponse:ResponsePagination
    {
        public List<GetCaseNewsPaperHistoryByIdDto> DTO { get; set; }
    }
}
