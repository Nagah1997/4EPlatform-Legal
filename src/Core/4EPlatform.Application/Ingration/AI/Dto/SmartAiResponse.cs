using _4EPlatform.Application.Proto;

namespace _4EPlatform.Application.Features.StudyAiFeature.Command
{
    public class SmartAiResponse
    {
        public Guid? HistoryId { get; set; }
        public int StatusCode { get; set; }
        public string? Result { get; set; }
        public List<OpeningKeyData> OpeningKeys { get; set; } = [];

    }

    public class KeyphrasesResult
    {
        public KeyphrasesValue Value { get; set; }
    }

    public class KeyphrasesValue
    {
        public List<KeyphraseItem> Items { get; set; }
    }

    public class KeyphraseItem
    {
        public string Keyphrase { get; set; }
        public string Source { get; set; }
        public string Reason { get; set; }
    }
}
