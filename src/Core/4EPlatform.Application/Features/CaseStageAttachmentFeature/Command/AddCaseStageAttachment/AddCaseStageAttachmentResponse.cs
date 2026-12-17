using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment
{
    public class AddCaseStageAttachmentResponse
    {
        public List<Guid> AttachmentIds { get; set; } = new List<Guid>();
    }
}
