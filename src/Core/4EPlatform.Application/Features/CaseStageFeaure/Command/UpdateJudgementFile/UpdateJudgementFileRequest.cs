using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.UpdateJudgementFile
{
    public class UpdateJudgementFileRequest
    {
        public Guid Id { get; set; }
        public Guid CaseId { get; set; }
        public Guid CaseStageId { get; set; }
        public IFormFile? File { get; set; }
        public string? FilePath { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Note { get; set; }
        public Guid? LkSecretLevelId { get; set; }
    }
     
}
