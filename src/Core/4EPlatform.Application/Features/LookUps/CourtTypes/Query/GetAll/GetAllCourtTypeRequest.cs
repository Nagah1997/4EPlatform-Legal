

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll
{
    public class GetAllCourtTypeRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? SearchTerm { get; set; }
    }
}
