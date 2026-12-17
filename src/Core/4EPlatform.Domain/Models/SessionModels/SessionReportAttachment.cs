using _4EPlatform.Domain.Models.SessionModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models.CaseModels
{
    public class SessionReportAttachment : AuditEntity<Guid>
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public Guid? SessionReportId { get; set; }
        public virtual SessionReport SessionReport { get; set; }
    }
}
