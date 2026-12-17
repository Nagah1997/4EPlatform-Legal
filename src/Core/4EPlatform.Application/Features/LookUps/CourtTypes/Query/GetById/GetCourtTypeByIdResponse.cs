using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetById
{
    public class GetCourtTypeByIdResponse : ResponsePagination
    {

        public List<GetCourtTypeByIdDTO>? dto { get; set; }
    }
}
