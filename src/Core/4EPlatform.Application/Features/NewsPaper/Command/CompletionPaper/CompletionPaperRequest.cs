using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.NewsPaper.Command.CompletionPaper
{
    public class CompletionPaperRequest
    {
        public Guid PaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Note { get; set; }
        public List<NewPaperAttachmentDto>? AttachmentDtos { get; set; } = new List<NewPaperAttachmentDto>();
    }
    public class NewPaperAttachmentDto
    {
        [PreventInjection(allowNewLines: true)]
        public string Name { get; set; }
        public IFormFile Attachment { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        public Guid LKAttachmentTypeId { get; set; }
        public Guid LKSecretLevelId { get; set; }
    }
}
