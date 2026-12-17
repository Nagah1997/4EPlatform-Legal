namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId
{
    public class GetCourtAreaByCourtTypeIdDTO
    {
        public Guid Id { get; set; }

        public required string NameAr { get; set; }
        public required string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public DateTime CreatedOn { set; get; }


    }
}
