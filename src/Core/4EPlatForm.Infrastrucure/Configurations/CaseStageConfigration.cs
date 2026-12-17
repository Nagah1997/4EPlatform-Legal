using _4EPlatform.Domain.Models.CaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class CaseStageConfigration : GenricConfigration<CaseStage, Guid>
    {
        public override void Configure(EntityTypeBuilder<CaseStage> builder)
        {
            base.Configure(builder);
            builder.Property(x => x.IsClaimed)
                .HasDefaultValue(true);
        }
    }
}
