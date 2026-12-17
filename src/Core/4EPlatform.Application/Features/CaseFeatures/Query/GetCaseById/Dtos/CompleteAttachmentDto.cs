using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CompleteAttachmentDto
    {
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? LkAttachmentTypeNameAr { get; set; }
        public string? LkAttachmentTypelNameEn { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public AttachmentAction AttachmentAction { get; set; } = AttachmentAction.Main;
        public Guid? LkSecretLevelId { get; set; }
        public string? LkSecretLevelNameAr { get; set; }
        public string? LkSecretLevelNameEn { get; set; }
        public Guid? CaseNewsPaperCommentId { get; set; }

    }
}
