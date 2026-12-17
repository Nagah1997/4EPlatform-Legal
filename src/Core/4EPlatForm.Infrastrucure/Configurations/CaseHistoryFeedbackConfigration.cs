using _4EPlatform.Domain.Models.CaseModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class CaseHistoryFeedbackConfigration : GenricConfigration<CaseHistoryFeedback, Guid>
    {
        public override void Configure(EntityTypeBuilder<CaseHistoryFeedback> builder)
        {
            base.Configure(builder);

            builder.HasOne(f => f.History)
                   .WithMany(h => h.CaseHistoryFeedbacks)
                   .HasForeignKey(f => f.HistoryId)
                   .OnDelete(DeleteBehavior.Cascade);

            // One like or dislike per user per history row. Comments have a null IsLiked, so the
            // filter leaves them out and a user can write as many as they like.
            builder.HasIndex(f => new { f.HistoryId, f.CreatedBy })
                   .IsUnique()
                   .HasFilter("[IsLiked] IS NOT NULL");
        }
    }
}
