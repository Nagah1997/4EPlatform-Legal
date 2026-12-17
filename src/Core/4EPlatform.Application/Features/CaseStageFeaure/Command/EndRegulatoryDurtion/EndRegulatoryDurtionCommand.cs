namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.EndRegulatoryDurtion
{
    public class EndRegulatoryDurtionCommand : IRequest<Result<EndRegulatoryDurtionResponse>>
    {
        public EndRegulatoryDurtionCommand(EndRegulatoryDurtionRequest request)
        {
            this.request = request;
        }

        public EndRegulatoryDurtionRequest request { get; set; }
    }
}
