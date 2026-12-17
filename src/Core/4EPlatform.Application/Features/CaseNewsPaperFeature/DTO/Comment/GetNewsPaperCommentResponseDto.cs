namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment
{
    public class GetNewsPaperCommentResponseDto
    {
        public Guid Id { get; set; }
        public string Comment { get; set; }

        public Guid CreatedUserId { get; set; }
        public string CreatedUserName { get; set; }
        public string CreatedUserProfilePicture { get; set; }
        public CommentType CommentType { get; set; }
        public CommentPreviosType CommentPreviosType { get; set; }

        public List<ToUserDataDto> toUserData { get; set; }
        public string? preversionName { get; set; }

        public DateTime CreatedOn { get; set; }

    }
}
