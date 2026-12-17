namespace _4EPlatform.Application.Features.CaseFeatures.Query.Dto
{
    public class CaseReferralDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public TeamMemberType? TeamMemberType { get; set; }
        public string Note { get; set; }
        public MemberAction? MemberAction { get; set; }
        public string? UserImage { get; set; }
        public string? UserName { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? CreatedByUserImage { get; set; }
        public TeamMemberType? FreomTeammemberType { get; set; }

        public DateTime? CreatedOn { get; set; }
    }
}