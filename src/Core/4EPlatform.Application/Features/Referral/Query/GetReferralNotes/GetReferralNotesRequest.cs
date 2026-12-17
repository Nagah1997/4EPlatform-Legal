namespace _4EPlatform.Application.Features.Referral.Query.GetReferralNotes
{
    public class GetReferralNotesRequest
    {
        public Guid CaseId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
