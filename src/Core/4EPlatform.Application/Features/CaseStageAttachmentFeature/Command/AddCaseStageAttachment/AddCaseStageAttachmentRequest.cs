using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment
{
    public class AddCaseStageAttachmentRequest
    {
        /// <summary>المرحلة التى سيُضاف إليها المستند — مطلوب</summary>
        [Required]
        public Guid CaseStageId { get; set; }

        /// <summary>الجلسة التى سيُضاف إليها المستند — اختيارى (إذا فارغ يُربط بالمرحلة فقط)</summary>
        public Guid? CaseStageSessionId { get; set; }

        /// <summary>الملفات المراد رفعها — مطلوب (pdf, jpg, png, docx, xlsx, txt, doc) — الحجم الأقصى 10MB</summary>
        
        public List<IFormFile> Attachments { get; set; } = new();

        /// <summary>مصدر المستند — مطلوب</summary>
        /// <remarks>1 = BOG (الديوان) | 2 = Court (المحكمة) | 3 = Rival (الخصم) | 4 = Other (أخرى)</remarks>
        [Required]
        public SourceType SourceType { get; set; }
        [Required]
        public Guid LkAttachmentTypeId { get; set; }

        [Required]
        public Guid LkSecretLevelId { get; set; }

        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
    }
}
