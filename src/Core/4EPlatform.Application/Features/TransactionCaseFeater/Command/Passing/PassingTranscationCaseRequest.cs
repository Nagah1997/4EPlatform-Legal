using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing
{
    public class PassingTranscationCaseRequest
    {
        public Guid? Id { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string CaseName { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? SummaryOfTheLawsuit { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? LawsuitDescription { get; set; }
        public Guid LKSecertLevelId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Attribution { get; set; } // أسانيد
        [PreventInjection(allowNewLines: true)]
        public string? TracsactionNumber { get; set; }
        public Guid? TransactionId { get; set; }
        public Guid? LKPleadingStageId { get; set; }  // مرحلة الترافع 
        public Guid? LKCaseStatusId { get; set; } // حالة القضيه 
        // فى حالة حالة الترافع تقديم  مطالبه بالاداء (JudgmentNumber , ExectionDocument)
       public ExectionDocument? ExectionDocument { get; set; } // سند التنفيذ
        [PreventInjection(allowNewLines: true)]
        public string? JudgmentNumber { get; set; }

        public Guid? UserId { get; set; }  // الاحاله الى
        public TeamMemberType? TeamMemberType { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string ReferralNote { get; set; } // ملاحظة الاحاله
        public List<TransactionAttachmentsDTO> TransactionAttachments { get; set; } = new List<TransactionAttachmentsDTO>();
        public List<ExtraAttachmentsDTO> ExtraAttachments { get; set; } = new List<ExtraAttachmentsDTO>();


    }

    public class ExtraAttachmentsDTO 
    {
        public Guid? Id { get; set; }
        public IFormFile? File { get; set; }
        public string? Name { get; set; }

        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public bool? IsDeleted { get; set; }


    }

    public class TransactionAttachmentsDTO
    {
        public Guid? Id { get; set; }

        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }

        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public bool? IsDeleted { get; set; }

    }

}
