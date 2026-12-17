using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CaseStageSessionAttachmentDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public SourceType SourceType { get; set; }
        public bool IsJudgementFile { get; set; } = false; // هل هو ملف حكم أم لا
        public DateTime CreatedOn { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public LkAttachmentTypeDto? LkAttachmentType { get; set; }
        public LKSecertLevelDto? LkSecretLevel { get; set; }
    }
}
