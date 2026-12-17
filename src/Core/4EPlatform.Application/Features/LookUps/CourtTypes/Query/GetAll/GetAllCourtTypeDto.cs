

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll
{
    public class GetAllCourtTypeDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public Guid? LKCaseDirectionId { get; set; }
        public DateTime CreateOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
