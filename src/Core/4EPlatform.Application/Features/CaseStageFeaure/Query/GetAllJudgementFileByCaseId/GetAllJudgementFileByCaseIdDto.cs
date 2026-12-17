using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId
{
    public class GetAllJudgementFileByCaseIdDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
        public LkAttachmentTypeDto? LkAttachmentType { get; set; }
        public LKSecertLevelDto? LkSecretLevel { get; set; }
        public DateTime CreatedOn { get; set; }
        public pleadingType? PleadingType { get; set; }
        public  CaseResult? CaseResult { get; set; }
        public string? JudgmentComment { get; set; } // منطوق الحكم 


    }
}
