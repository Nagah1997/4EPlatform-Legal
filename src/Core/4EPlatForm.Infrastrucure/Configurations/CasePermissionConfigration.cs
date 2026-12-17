using _4EPlatform.Domain.Models.CaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class CasePermissionConfigration : GenricConfigration<CasePermission, Guid>
    {
        public override void Configure(EntityTypeBuilder<CasePermission> builder)
        {
            base.Configure(builder);

            builder.HasOne(x => x.Case)
                .WithMany(x => x.CasePermissions)
                .HasForeignKey(x => x.CaseId)
                .OnDelete(DeleteBehavior.NoAction);

                builder.HasOne(x => x.CaseTeamMember)
                 .WithMany(x => x.CasePermissions)
                    .HasForeignKey(x => x.CaseTeamMemberId)
                    .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
