using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardResponse
    {
        public List<GetAllNewspaperperCaseDashboardResponseDTO> Newspapers { get; set; } = new List<GetAllNewspaperperCaseDashboardResponseDTO>();

        public ResponsePagination ResponsePagination { get; set; } = new ResponsePagination();

    }
}
