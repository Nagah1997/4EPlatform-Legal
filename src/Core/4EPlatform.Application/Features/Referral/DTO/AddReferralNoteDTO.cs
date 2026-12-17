namespace _4EPlatform.Application.Features.Referral.DTO
{
    public class AddReferralNoteDTO
    {
        public Guid? Id { get; set; }

        [PreventInjection(allowNewLines:true)]
        public string Note { get; set; }

        public TeamMemberType? teamMemberType { get; set; }
        public MemberAction MemberAction { get; set; } = MemberAction.Referral;
    }
}
