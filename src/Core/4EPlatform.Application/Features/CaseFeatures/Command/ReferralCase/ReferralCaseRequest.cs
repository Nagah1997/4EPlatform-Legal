using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase
{ 
    public class ReferralCaseRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? ReferralNote { get; set; }

        [ScriptEditor]
        public string? NewsPaperTemplateContent { get; set; }
        public Guid? FianlReportNewsPaperId { get; set; }
    }

}
