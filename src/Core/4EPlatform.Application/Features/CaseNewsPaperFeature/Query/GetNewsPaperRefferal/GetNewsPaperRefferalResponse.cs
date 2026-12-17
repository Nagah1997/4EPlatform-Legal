using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperRefferal
{
    public class GetNewsPaperRefferalResponse
    {
        public List<NewsPaperRefferalReturnDto> GetNewsPaperRefferalReturnDto { get; set; }
        public ResponsePagination ResponsePagination { get; set; } = new ResponsePagination();

    }
}
