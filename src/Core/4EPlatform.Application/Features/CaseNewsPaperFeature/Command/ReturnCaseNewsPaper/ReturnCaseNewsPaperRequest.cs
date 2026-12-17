using System;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.ReturnCaseNewsPaper
{
    public class ReturnCaseNewsPaperRequest
    {
        public Guid CaseNewsPaperId { get; set; }
        public Guid TeamMemberId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
      
        [ScriptEditor]
        public string? Description { get; set; }
    }
}
