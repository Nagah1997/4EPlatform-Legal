namespace _4EPlatform.Application.Features.StudyAiFeature.Command
{
    public interface ICommentAware
    {
        string? AdditionalComment { get; set; }
        List<IFormFile>? AdditionalCommentFiles { get; set; }
    }
}
