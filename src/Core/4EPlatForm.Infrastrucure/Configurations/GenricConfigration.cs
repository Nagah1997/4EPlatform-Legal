namespace _4EPlatForm.Infrastrucure.Configurations
{
    public class GenricConfigration<T, Key> : IEntityTypeConfiguration<T> where T : AuditEntity<Key>
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasQueryFilter(e => e.State == State.NotDeleted);

        }
    }
}
