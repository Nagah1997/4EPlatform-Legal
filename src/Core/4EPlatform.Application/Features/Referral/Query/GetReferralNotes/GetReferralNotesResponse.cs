using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.Referral.Query.GetReferralNotes
{
    public class GetReferralNotesResponse : ResponsePagination
    {
        public List<GetReferralNotesResponseDTO> ReferralNotes { get; set; } = new();
    }

    public class GetReferralNotesResponseDTO
    {
        public Guid Id { get; set; }
        public Guid? FromUserId { get; set; }
        public string? FromUserName { get; set; }
        public string? FromUserImage { get; set; }
        public string? FromUserRole { get; set; }
        public Guid? ToUserId { get; set; }
        public string? ToUserName { get; set; }
        public string? ToUserImage { get; set; }
        public string? ToUserRole { get; set; }

        public string Note { get; set; }
        public MemberAction? MemberAction { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
