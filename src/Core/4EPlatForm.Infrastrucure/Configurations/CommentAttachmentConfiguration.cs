using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class CommentAttachmentConfiguration : GenricConfigration<CaseNewsPaperAttachment, Guid>
    {
    }
}
