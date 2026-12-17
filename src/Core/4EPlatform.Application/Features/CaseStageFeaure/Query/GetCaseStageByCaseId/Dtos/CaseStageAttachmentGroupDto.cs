using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CaseStageAttachmentGroupDto
    {
        public DateTime CreatedOn { get; set; }
        public List<CaseStageAttachmentDto> Attachments { get; set; } = new();
    }
}
