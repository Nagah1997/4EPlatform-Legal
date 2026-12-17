namespace _4EPlatform.Application.Features.NewsPaper.Command.AcceptPaper
{
    public class AcceptPaperRequest
    {
        public Guid NewPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string CaseNumber { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public SourceType SourceType { get; set; }
        public DateTime RegulatoryDuration { get; set; }
        public Guid CourtAreaId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? JudgementName { get; set; }

    }
}
