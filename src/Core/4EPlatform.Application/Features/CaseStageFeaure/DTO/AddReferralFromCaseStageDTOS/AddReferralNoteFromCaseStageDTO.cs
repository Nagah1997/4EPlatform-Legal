namespace _4EPlatform.Application.Features.CaseStageFeaure.DTO.AddReferralFromCaseStageDTOS
{
    public class AddReferralNoteFromCaseStageDTO
    {
        public Guid? referralId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Note { get; set; }

        public TeamMemberType? teamMemberType { get; set; }
        public MemberAction MemberAction { get; set; } = MemberAction.Referral;
    }
}
