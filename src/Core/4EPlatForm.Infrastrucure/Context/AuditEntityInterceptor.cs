using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

public class AuditEntityInterceptor : SaveChangesInterceptor
{
    private readonly ILogger<AuditEntityInterceptor> _logger;

    public AuditEntityInterceptor(ILogger<AuditEntityInterceptor> logger)
    {
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (eventData.Context != null)
        {
            ValidateAuditEntities(eventData.Context);
        }
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        if (eventData.Context != null)
        {
            ValidateAuditEntities(eventData.Context);
        }
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ValidateAuditEntities(DbContext context)
    {
        var entries = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Entity is AuditEntity<Guid> auditGuid)
            {
                if (entry.State == EntityState.Added && auditGuid.CreatedBy == Guid.Empty)
                {
                    _logger.LogError(
                        "Entity '{EntityType}' has CreatedBy = Guid.Empty. Entity ID: {EntityId}",
                        entry.Entity.GetType().Name,
                        auditGuid.Id);

                    throw new InvalidOperationException(
                        $"Entity '{entry.Entity.GetType().Name}' has CreatedBy = Guid.Empty.");
                }

                if (entry.State == EntityState.Modified && auditGuid.UpdatedBy == Guid.Empty)
                {
                    _logger.LogError(
                        "Entity '{EntityType}' has UpdatedBy = Guid.Empty. Entity ID: {EntityId}",
                        entry.Entity.GetType().Name,
                        auditGuid.Id);

                    throw new InvalidOperationException(
                        $"Entity '{entry.Entity.GetType().Name}' has UpdatedBy = Guid.Empty.");
                }
            }
        }
    }
}
