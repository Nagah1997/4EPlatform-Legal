namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.EndOfThePeriodForExchangingMemo
{
    public class EndOfThePeriodForExchangingMemoCommand : IRequest<Result<EndOfThePeriodForExchangingMemoResponse>>
    {
        public EndOfThePeriodForExchangingMemoCommand(EndOfThePeriodForExchangingMemoRequest endOfThePeriodForExchangingMemoRequest)
        {
            EndOfThePeriodForExchangingMemoRequest = endOfThePeriodForExchangingMemoRequest;
        }

        public EndOfThePeriodForExchangingMemoRequest EndOfThePeriodForExchangingMemoRequest { get; set; }


    }
}
