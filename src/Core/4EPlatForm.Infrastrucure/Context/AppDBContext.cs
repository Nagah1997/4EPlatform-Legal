using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.SessionModels;
using _4EPlatform.Domain.Models.Setting;

namespace _4EPlatForm.Infrastrucure.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        
        // CaseModels DbSets
        public virtual DbSet<Case> Cases { get; set; }
        public virtual DbSet<AttachmentCase> AttachmentCases { get; set; }
        public virtual DbSet<CaseCategory> CaseCategories { get; set; }
        public virtual DbSet<CaseOpeningKey> CaseOpeningKeys { get; set; }
        public virtual DbSet<CasePermission> CasePermissions { get; set; }
        public virtual DbSet<CasePerson> CasePersons { get; set; }
        public virtual DbSet<CaseReferral> CaseReferrals { get; set; }
        public virtual DbSet<CaseRelation> CaseRelations { get; set; }
        public virtual DbSet<CaseStage> CaseStages { get; set; }
        public virtual DbSet<CaseTeamMember> CaseTeamMembers { get; set; }
        public virtual DbSet<History> Histories { get; set; }
        public virtual DbSet<LawsuitRequest> LawsuitRequests { get; set; }
        public virtual DbSet<Litigant> Litigants { get; set; }
        public virtual DbSet<TeamCaseStage> TeamCaseStages { get; set; }
        public virtual DbSet<CaseGeneralNote> CaseGeneralNotes { get; set; }
        public virtual DbSet<TransactionAttachmentNote> TransactionAttachmentNotes { get; set; }


        // LookUps DbSets
        public virtual DbSet<CaseDirection> CaseDirections { get; set; }
        public virtual DbSet<CourtArea> CourtAreas { get; set; }
        public virtual DbSet<CourtType> CourtTypes { get; set; }
        public virtual DbSet<LawsuitType> LawsuitTypes { get; set; }
        public virtual DbSet<LkCaseStatus> LkCaseStatuses { get; set; }
        public virtual DbSet<PleadingStage> PleadingStages { get; set; }
        public virtual DbSet<CaseNewsPaper> CaseNewsPapers { get; set; }
        public virtual DbSet<CaseNewsPaperComment> CaseNewsPaperComments { get; set; }
        public virtual DbSet<CommentMention> CommentMentions { get; set; }
        public virtual DbSet<CaseNewsPaperAttachment> CaseNewsPaperAttachments { get; set; }
        public virtual DbSet<CaseNewsPaperDefense> CaseNewsPaperDefenses { get; set; }
        public virtual DbSet<CaseStageSession> CaseStageSessions { get; set; }
        public virtual DbSet<CaseStageAttachment> CaseStageAttachment { get; set; }
        public virtual DbSet<SessionReport> SessionReports { get; set; }
        public virtual DbSet<SessionReportAttachment> SessionReportAttachments { get; set; }
        public virtual DbSet<ExecutionProccess> ExectionProccesses { get; set; }
        public virtual DbSet<NewsPaperReply> NewsPaperReplies { get; set; }
        public virtual DbSet<SettingCaseStage> SettingCaseStages { get; set; }
        public virtual DbSet<RegulatoryDuration> RegulatoryDuration { get; set; }
        public virtual DbSet<CaseStageExecution> CaseStageExecutions { get; set; }
        public virtual DbSet<CaseNewsPaperFieldOptin> CaseNewsPaperFieldOptins { get; set; }

        public virtual DbSet<CaseHistoryAttachment> CaseHistoryAttachments { get; set; }
        public virtual DbSet<CaseHistoryFeedback> CaseHistoryFeedbacks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
        public bool AllMigrationsApplied()
        {
            var applied = this.GetService<IHistoryRepository>()
                .GetAppliedMigrations()
                .Select(m => m.MigrationId);

            var total = this.GetService<IMigrationsAssembly>()
                .Migrations
                .Select(m => m.Key);

            return !total.Except(applied).Any();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
        public void Migrate()
        {
            this.Database.Migrate();
        }
    }
}
