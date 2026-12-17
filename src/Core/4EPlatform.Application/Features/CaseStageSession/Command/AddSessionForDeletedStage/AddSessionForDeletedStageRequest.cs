namespace _4EPlatform.Application.Features.CaseStageSession.Command.AddSessionForDeletedStage
{
    public class AddSessionForDeletedStageRequest
    {
        public Guid CaseStageId { get; set; }
        public Guid CourtAreaId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime DateExchangeMemo { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string ? JudgementName { get; set; }
        public IFormFile? Attachment { get; set; }
    }
}
