namespace _4EPlatform.Application.Features.StudyAiFeature.Command
{
    public interface ISessionAware
    {
        string? SessionId { get; set; }
    }
}
