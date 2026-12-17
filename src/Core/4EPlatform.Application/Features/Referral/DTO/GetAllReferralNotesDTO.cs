namespace _4EPlatform.Application.Features.Referral.DTO
{
    public class GetAllReferralNotesDTO
    {
        public Guid CaseId { get; set; }

        public int ReferalPageNumber { get; set; } = 1;
        public int ReferalPageSize { get; set; } = 10;

        public int DocumentPageNumber { get; set; } = 1;
        public int DocumentPageSize { get; set; } = 10;
    }
}
