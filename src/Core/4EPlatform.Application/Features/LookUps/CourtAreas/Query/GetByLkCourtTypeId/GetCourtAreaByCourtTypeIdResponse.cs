using _4EPlatForm.Infrastrucure.Pagination;


namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId
{
    public class GetCourtAreaByCourtTypeIdResponse : ResponsePagination
    {
        public List<GetCourtAreaByCourtTypeIdDTO> ?dto { get; set; }
    
    }
}
