using System;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.WithdrawCaseNewsPaper
{
    public class WithdrawCaseNewsPaperRequest
    {
        public Guid CaseNewsPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]

        public string? Note { get; set; }
    }
}
