namespace _4EPlatform.Application.Features.Referral.Command.CreateReferralNote
{
    public class CreateReferralNoteRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Note { get; set; } = null!;
        public TeamMemberType? TeamMemberType { get; set; }
    }
}
