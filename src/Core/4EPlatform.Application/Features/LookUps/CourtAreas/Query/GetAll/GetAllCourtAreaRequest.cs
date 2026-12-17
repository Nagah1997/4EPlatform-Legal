

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll
{
    public class GetAllCourtAreaRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? SearchTerm { get; set; }
    }
}
