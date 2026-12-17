namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.TheProcessHasNotResumed
{
    public class TheProcessHasNotResumedCommand : IRequest<Result<TheProcessHasNotResumedResponse>>
    {
        public TheProcessHasNotResumedRequest TheProcessHasNotResumedRequest { get; set; }

        public TheProcessHasNotResumedCommand(TheProcessHasNotResumedRequest theProcessHasNotResumedRequest)
        {
            TheProcessHasNotResumedRequest = theProcessHasNotResumedRequest;
        }

    }
}
