namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateJudgment
{
    public class UpdateJudgmentRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Judgment { get; set; }
    }

}
