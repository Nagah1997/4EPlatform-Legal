using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardRequest
    {
        public GetAllNewspaperperCaseDashboardRequestDto GetAllNewspaperperCaseDashboardRequestDto { get; set; }

        public GetAllNewspaperperCaseDashboardRequest(GetAllNewspaperperCaseDashboardRequestDto getAllNewspaperperCaseDashboardRequestDto)
        {
            GetAllNewspaperperCaseDashboardRequestDto = getAllNewspaperperCaseDashboardRequestDto;
        }

    }
}
