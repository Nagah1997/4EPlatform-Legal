namespace _4EPlatform.Application.Features.StudyAiFeature.Command
{
    /// <summary>
    /// الحقول المشتركة بين كل الـ AI Endpoints.
    /// </summary>
    public abstract class BaseRequest
    {
        // ========== المصدر ==========
        public IFormFile? File { get; set; }
        public string? Text { get; set; }
        public string? Url { get; set; }

        // ========== خيارات عامة ==========
        public bool BypassCache { get; set; } = true;

        // ========== Helpers ==========
        public virtual bool HasAnySource() =>
            (File is not null && File.Length > 0)
            || !string.IsNullOrWhiteSpace(Text)
            || !string.IsNullOrWhiteSpace(Url);

        public virtual Dictionary<string, string?> ToFields()
        {
            var fields = new Dictionary<string, string?>
            {
                ["text"] = Text,
                ["url"] = Url,
                ["bypass_cache"] = BypassCache.ToString().ToLower()
            };

            if (this is IReasoningAware r && !string.IsNullOrWhiteSpace(r.IncludeReasoning))
                fields["include_reasoning"] = r.IncludeReasoning;

            if (this is ISessionAware s && !string.IsNullOrWhiteSpace(s.SessionId))
                fields["session_id"] = s.SessionId;

            if (this is ICommentAware c && !string.IsNullOrWhiteSpace(c.AdditionalComment))
                fields["additional_comment"] = c.AdditionalComment;

            return fields
                .Where(kv => !string.IsNullOrWhiteSpace(kv.Value))
                .ToDictionary(kv => kv.Key, kv => kv.Value);
        }

        public virtual List<KeyValuePair<string, IFormFile>> ToFiles()
        {
            var files = new List<KeyValuePair<string, IFormFile>>();

            if (File is not null && File.Length > 0)
                files.Add(new("file", File));

            if (this is ICommentAware c && c.AdditionalCommentFiles?.Any() == true)
                files.AddRange(c.AdditionalCommentFiles
                    .Where(f => f.Length > 0)
                    .Select(f => new KeyValuePair<string, IFormFile>(
                        "additional_comment_files", f)));

            if (this is IAudioCommentAware a &&
                a.AdditionalCommentAudio is not null &&
                a.AdditionalCommentAudio.Length > 0)
                files.Add(new("additional_comment_audio", a.AdditionalCommentAudio));

            return files;
        }
    }
}
