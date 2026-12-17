namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId
{
    public record GetCourtAreaByCourtTypeIdRequest
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
     
    }
}
