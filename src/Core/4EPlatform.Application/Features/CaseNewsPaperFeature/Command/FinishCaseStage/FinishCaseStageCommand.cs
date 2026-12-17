namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.NotObjection
{
    public class FinishCaseStageCommand : IRequest<Result<FinishCaseStageReponse>>
    {
        public FinishCaseStageRequest Request { get; set; }

        public FinishCaseStageCommand(FinishCaseStageRequest request)
        {
            Request = request;
        }
    
    }
}
