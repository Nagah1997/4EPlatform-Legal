namespace _4EPlatform.Application.Features.CaseStageSession.Command.Remove
{
    public class RemoveCaseStageSessionCommand : IRequest<Result<RemoveCaseStageSessionResponse>>
    {
        public Guid SessionId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
    }
}
