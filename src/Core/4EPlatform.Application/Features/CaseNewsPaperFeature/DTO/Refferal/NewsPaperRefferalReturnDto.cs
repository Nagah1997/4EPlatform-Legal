namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal
{
    public class NewsPaperRefferalReturnDto
    {
        public Guid ReferralId { get; set; }
        public string ReferalContent { get; set; }

        public Guid CreatedById { get; set; }
        public string? CreatedByImageUrl { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedByJobTitle { get; set; }

        public Guid ToUserId { get; set; }
        public string? ToUserImageUrl { get; set; }
        public string? ToUserName { get; set; }
        public string? ToUserJobTitle { get; set; }

        public MemberAction? MemberAction { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
