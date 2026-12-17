using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllCasesForDashboard
{
    public class GetAllCasesForDashboardResponse : ResponsePagination
    {
        public List<GetAllCasesForDashboardDto> Cases { get; set; } = new();
    }

    public class GetAllCasesForDashboardDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
    }
}
