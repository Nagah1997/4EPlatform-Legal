

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetById
{
    public class GetCourtAreaByIdDTO
    {
        public Guid? LKCourtTypeId { get; set; }

        public required string NameAr { get; set; }
        public required string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public DateTime CreatedOn { set; get; }
    }
}
