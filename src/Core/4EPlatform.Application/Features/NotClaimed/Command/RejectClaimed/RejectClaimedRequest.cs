

namespace _4EPlatform.Application.Features.NotClaimed.Command.RejectClaimed
{
    public class RejectClaimedRequest
    {
        public Guid CaseStageID { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        public IFormFile? RivalAttachment { get; set; }
    }
}
