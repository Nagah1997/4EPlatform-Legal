using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ArchiveCase
{ 
    public class ArchiveCaseRequest
    {
        public Guid CaseId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? ReferralNote { get; set; }
        [ScriptEditor]
        public string? NewspaperTemplateContent { get; set; }
    }

}
