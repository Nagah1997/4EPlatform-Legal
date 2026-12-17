namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.EndOfThePeriodForExchangingMemo
{
    public class EndOfThePeriodForExchangingMemoRequest
    {
        public Guid CaseStageId { get; set; }
        public Guid SessionId { get; set; }
    }
}
