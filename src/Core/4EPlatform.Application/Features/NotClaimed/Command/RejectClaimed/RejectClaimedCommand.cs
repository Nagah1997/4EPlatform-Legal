namespace _4EPlatform.Application.Features.NotClaimed.Command.RejectClaimed
{
    public class RejectClaimedCommand : IRequest<Result<RejectClaimedResponse>>
    {
        public RejectClaimedRequest _request { get; set; }
        public RejectClaimedCommand(RejectClaimedRequest request)
        {
            _request = request;
        }
    }
}
