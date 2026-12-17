

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll
{
    public class GetAllCourtAreaDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public Guid? LKCourtTypeId { get; set; }
        public DateTime CreateOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
