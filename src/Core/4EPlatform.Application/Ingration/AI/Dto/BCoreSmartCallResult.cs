namespace _4EPlatform.Application.Features.StudyAiFeature.Command
{
    public class BCoreSmartCallResult
    {
        public bool IsSuccess { get; set; }
        public int StatusCode { get; set; }

        /// <summary>The raw response body (JSON). This is what gets stored in NewValue.</summary>
        public string? Content { get; set; }

        public string? Error { get; set; }
    }
}
