using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile
{
    public class AddJudgementFileDto
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public IFormFile? AttachmentFile { get; set; }
        [PreventInjection]
        public string? FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public Guid? CaseStageSessionId { get; set; }
        public SourceType SourceType { get; set; }

        public Guid CaseId { get; set; }

    }
}
