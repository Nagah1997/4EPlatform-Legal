using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseByIdCompleteDataDto
    {
        public string? Note { get; set; }
        public List<CompleteAttachmentDto>? CompleteAttachments { get; set; } = new List<CompleteAttachmentDto>();


    }
}
