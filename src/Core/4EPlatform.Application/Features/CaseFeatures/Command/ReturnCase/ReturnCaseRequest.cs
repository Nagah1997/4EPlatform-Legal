using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReturnCase
{ 
    public class ReturnCaseRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? ReferralNote { get; set; }
        public Guid TeamMemberId { get; set; }
        
        [ScriptEditor]
        public string? Description { get; set; }
    }

}
