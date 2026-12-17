using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardQuery : IRequest<Result<GetAllNewspaperperCaseDashboardResponse>>
    {
        public GetAllNewspaperperCaseDashboardRequestDto Dto { get; set; }

        public GetAllNewspaperperCaseDashboardQuery(GetAllNewspaperperCaseDashboardRequestDto dto)
        {
            Dto = dto;
        }

    }
}
