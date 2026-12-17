
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll
{
    public class GetAllCourtAreaResponse : ResponsePagination
    {
        public DateTime? LastUpdated { get; set; }
        public List<GetAllCourtAreaDto> dto { get; set; }
    }
}
