namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetById
{
    public class GetCourtTypeByIdDTO
    {
        public Guid? LKCaseDirectionId { get; set; }

        public required string NameAr { get; set; }
        public required string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public DateTime CreatedOn { set; get; }
    }
}
