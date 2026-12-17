namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.DepositeCaseNewsPaper
{
    public class DepositCaseNewsPaperRequest
    {
        public Guid NewspaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string CaseNumber { get; set; }
    }
}
