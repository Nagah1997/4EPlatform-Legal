
using _4EPlatForm.Infrastrucure.Pagination;


namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll
{
    public class GetAllCourtTypeResponse : ResponsePagination
    {
        public DateTime? LastUpdated { get; set; }
        public List<GetAllCourtTypeDto> dto { get; set; }
    }
}
