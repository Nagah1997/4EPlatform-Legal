namespace _4EPlatform.Application.Features.CaseStageSession.Command.AddSessionForDeletedStage
{
    public class AddSessionForDeletedStageCommand : IRequest<Result<AddSessionForDeletedStageResponse>>
    {
        public AddSessionForDeletedStageRequest Request { get; set; }
    }
}
