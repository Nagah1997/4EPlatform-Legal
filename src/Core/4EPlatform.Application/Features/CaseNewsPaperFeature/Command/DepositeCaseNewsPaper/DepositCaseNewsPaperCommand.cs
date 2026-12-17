namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.DepositeCaseNewsPaper
{
    public class DepositCaseNewsPaperCommand : IRequest<Result<DepositCaseNewsPaperResponse>>
    {
        public DepositCaseNewsPaperRequest Request { get; set; }
        public DepositCaseNewsPaperCommand(DepositCaseNewsPaperRequest request)
        {
            this.Request = request;
        }
    }
}
