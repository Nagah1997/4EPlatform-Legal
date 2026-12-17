namespace _4EPlatform.Application.Features.Referral.DTO
{
    public class GetAllReferralNotesResponseDTO
    {
        public Guid Id { get; set; }
        public Guid FromUserId { get; set; }
        public string FromUserName { get; set; }
        public string FromUserImage { get; set; }
        public TeamMemberType? FromUserRole { get; set; }
        public Guid ToUserId { get; set; }
        public string ToUserName { get; set; }
        public string ToUserImage { get; set; }
        public TeamMemberType? ToUserRole { get; set; }
        public string Note { get; set; }
        public MemberAction? MemberAction { get; set; }
        public DateTime CreatedAt { get; set; }


    }
}
