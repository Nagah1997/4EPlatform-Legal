using System.Dynamic;
using System.Text.Json;

namespace _4EPlatForm.Infrastrucure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDBContext _context;
        private IDbContextTransaction _transaction;
        public Guid _loggedInUserId;
        public UnitOfWork(AppDBContext context, IHttpContextAccessor _httpContextAccessor)
        {
            _context = context;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            repoistories = new Hashtable();

        }
        Hashtable repoistories;
        public IGRepository<TEntity> Repository<TEntity>() where TEntity : AuditEntity<Guid>
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;


        }
        public IGRepository<TEntity> LK_Repository<TEntity>() where TEntity : AuditEntity<int>
        {
            var key = typeof(TEntity).Name;
            if (!repoistories.ContainsKey(key))
            {
                var repository = new GRepository<TEntity>(_context);
                repoistories.Add(key, repository);
            }
            return repoistories[key] as IGRepository<TEntity>;


        }
        #region Transaction
        public void BeginTransaction() => _transaction = _context.Database.BeginTransaction();
        public async Task BeginTransactionAsync() => _transaction = await _context.Database.BeginTransactionAsync();
        public void Commit() => _transaction.Commit();
        public async Task CommitAsync() => await _transaction.CommitAsync();
        public void Rollback() => _transaction?.Rollback();
        public async Task RollbackAsync() => await _transaction.RollbackAsync();

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        public async Task DisposeAsync()
        {
            await _transaction.DisposeAsync();
            await _context.DisposeAsync();
        }
        #endregion

        #region SaveChanges
        public void SaveChanges()
        {
            try
            {
                var tablesName = new List<string>() { "Case", "CaseStage", "CaseNewsPaper" };
                var tablesNameExpaxtionEdit = new List<string>() { "CaseNewsPaper" };
                var auditFields = new List<string> { "UpdatedOn", "UpdatedBy", "CreatedOn", "CreatedBy" };

                var entries = _context.ChangeTracker.Entries()
                       .Where(e => (e.Entity is BaseEntity<Guid>) && (
                         e.State == EntityState.Added
                                  || e.State == EntityState.Modified)).ToList();

                foreach (var entityEntry in entries)
                {
                    var tableName = entityEntry.Entity.GetType().Name.Replace("Proxy", "");

                    if (entityEntry.State == EntityState.Modified)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedBy = _loggedInUserId;
                        entityEntry.Property("CreatedOn").IsModified = false;
                        entityEntry.Property("CreatedBy").IsModified = false;

                        #region history
                        if (tablesName.Any(name => tableName == name))
                        {
                            if (tableName == "CaseNewsPaper" &&
                                entityEntry.Property("CaseStatus").CurrentValue is CaseStatus status &&
                                status == CaseStatus.Returned)
                            {
                                continue;
                            }
                            // Get changes EXCLUDING audit fields
                            var changes = entityEntry.Properties
                                .Where(p => !auditFields.Contains(p.Metadata.Name))
                                .Select(p => new
                                {
                                    Property = p.Metadata.Name,
                                    OriginalValue = p.OriginalValue,
                                    CurrentValue = p.CurrentValue
                                });

                            // Check if there are any meaningful changes
                            bool hasRealChanges = changes.Any(change =>
                            {
                                if (change.OriginalValue == null && change.CurrentValue == null)
                                    return false;
                                if (change.OriginalValue == null || change.CurrentValue == null)
                                    return true;
                                return change.OriginalValue.ToString() != change.CurrentValue.ToString();
                            });

                            // Skip history if only audit fields changed
                            if (!hasRealChanges)
                                continue;

                            if (((AuditEntity<Guid>)entityEntry.Entity).State == 0 && !tablesNameExpaxtionEdit.Any(name => tableName == name))
                            {
                                dynamic OriginalObj = new ExpandoObject();
                                dynamic CurrentObj = new ExpandoObject();
                                foreach (var change in changes)
                                {
                                    if (change.OriginalValue is not null && change.CurrentValue is not null)
                                    {
                                        if (change.OriginalValue.ToString() != change.CurrentValue.ToString())
                                        {
                                            AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                            AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                        }
                                    }
                                    else if (change.OriginalValue is not null || change.CurrentValue is not null)
                                    {
                                        if (change.OriginalValue is not null)
                                            AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                        if (change.CurrentValue is not null)
                                            AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                    }
                                }

                                string jsonStringOriginal = JsonSerializer.Serialize(OriginalObj);
                                string jsonStringCurrent = JsonSerializer.Serialize(CurrentObj);
                                Guid? caseId = null;
                                Guid? caseStageId = null;
                                Guid? caseNewsPaperId = null;

                                if (entityEntry.Entity.GetType().GetProperty("CaseId") != null)
                                {
                                    caseId = entityEntry.Entity.GetType()
                                    .GetProperty("CaseId")
                                    ?.GetValue(entityEntry.Entity) as Guid? ?? Guid.Empty;
                                }

                                if (entityEntry.Entity.GetType().GetProperty("CaseStageId") != null)
                                {
                                    caseStageId = entityEntry.Entity.GetType()
                                         .GetProperty("CaseStageId")
                                        ?.GetValue(entityEntry.Entity) as Guid? ?? Guid.Empty;
                                }

                                _context.Histories.Add(new _4EPlatform.Domain.Models.CaseModels.History
                                {
                                    TableName = tableName,
                                    RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                    Action = HistoryAction.Put,
                                    CaseId = tableName == "Case" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseId,
                                    CaseStageId = tableName == "CaseStage" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseStageId,
                                    OldValue = jsonStringOriginal,
                                    NewValue = jsonStringCurrent,
                                    CreatedBy = _loggedInUserId,
                                    CreatedOn = DateTime.Now,
                                    CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId

                                });
                            }
                            else if(!tablesNameExpaxtionEdit.Any(name => tableName == name))
                            {
                                var deleteChanges = entityEntry.Properties
                                    .Where(p => !auditFields.Contains(p.Metadata.Name))
                                    .Select(p => new
                                    {
                                        Property = p.Metadata.Name,
                                        OriginalValue = p.OriginalValue,
                                    });

                                dynamic OriginalObj = new ExpandoObject();
                                foreach (var change in deleteChanges)
                                {
                                    if (change.OriginalValue is not null)
                                    {
                                        AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                    }
                                }

                                string jsonStringOriginal = JsonSerializer.Serialize(OriginalObj);
                                Guid? caseId = null;
                                Guid? caseStageId = null;
                                Guid? caseNewsPaperId = null;

                                if (entityEntry.Entity.GetType().GetProperty("CaseId") != null)
                                {
                                    caseId = entityEntry.Entity.GetType()
                                    .GetProperty("CaseId")
                                    ?.GetValue(entityEntry.Entity) as Guid? ?? Guid.Empty;
                                }

                                if (entityEntry.Entity.GetType().GetProperty("CaseStageId") != null)
                                {
                                    caseStageId = entityEntry.Entity.GetType()
                                         .GetProperty("CaseStageId")
                                        ?.GetValue(entityEntry.Entity) as Guid? ?? Guid.Empty;
                                }

                                _context.Histories.Add(new _4EPlatform.Domain.Models.CaseModels.History
                                {
                                    TableName = tableName,
                                    RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                    Action = HistoryAction.Delete,
                                    CaseId = tableName == "Case" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseId,
                                    CaseStageId = tableName == "CaseStage" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseStageId,
                                    OldValue = jsonStringOriginal,
                                    CreatedBy = _loggedInUserId,
                                    CreatedOn = DateTime.Now,
                                    CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId

                                });
                            }
                        }
                        #endregion
                    }

                    if (entityEntry.State == EntityState.Added)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedBy = _loggedInUserId;

                        #region history

                        //History
                        if (tablesName.Any(name => tableName == name))
                        {
                            if (tableName == "CaseNewsPaper" &&
                               entityEntry.Property("CaseStatus").CurrentValue is CaseStatus status &&
                               status == CaseStatus.Returned)
                            {
                                continue;
                            }
                            var changes = entityEntry.Properties.Select(p => new
                            {
                                Property = p.Metadata.Name,
                                CurrentValue = p.CurrentValue
                            });
                            dynamic CurrentObj = new ExpandoObject();
                            foreach (var change in changes)
                            {
                                if (change.CurrentValue is not null)
                                {
                                    AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                }
                            }

                            string jsonStringCurrent = JsonSerializer.Serialize(CurrentObj);
                            Guid? caseId = null;
                            Guid? caseStageId = null;
                            Guid? caseNewsPaperId = null;

                            if (entityEntry.Entity.GetType().GetProperty("CaseId")?.GetValue(entityEntry.Entity) != null)
                            {
                                caseId = entityEntry.Entity.GetType()
                                .GetProperty("CaseId")
                                ?.GetValue(entityEntry.Entity) as Guid?;
                            }


                            if (entityEntry.Entity.GetType().GetProperty("CaseStageId")?.GetValue(entityEntry.Entity) != null)
                            {

                                caseStageId = entityEntry.Entity.GetType()
                                     .GetProperty("CaseStageId")
                                    ?.GetValue(entityEntry.Entity) as Guid?;
                            }



                            _context.Histories.Add(new _4EPlatform.Domain.Models.CaseModels.History
                            {
                                TableName = tableName,
                                RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                Action = HistoryAction.Post,
                                CaseId = tableName == "Case" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseId,
                                CaseStageId = tableName == "CaseStage" ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity) : caseStageId,
                                NewValue = jsonStringCurrent,
                                CreatedBy = _loggedInUserId,
                                CreatedOn = DateTime.Now,
                                CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId

                            });

                        }

                        #endregion

                    }
                }

                if (_context.Database.CurrentTransaction == null)
                    BeginTransaction();

                _context.SaveChanges();
            }
            catch (Exception)
            {
                Rollback();
                throw; // Re-throw to not swallow exceptions
            }


        }
        public async Task SaveChangesAsync()
        {
            try
            {
                var tablesName = new List<string>() { "Case", "CaseStage", "CaseNewsPaper" };
                var tablesNameExpaxtionEdit = new List<string>() { "CaseNewsPaper" };
                var auditFields = new List<string> { "UpdatedOn", "UpdatedBy", "CreatedOn", "CreatedBy" };

                var entries = _context.ChangeTracker.Entries()
                       .Where(e => (e.Entity is BaseEntity<Guid>) && (
                         e.State == EntityState.Added
                                  || e.State == EntityState.Modified)).ToList();

                foreach (var entityEntry in entries)
                {
                    var tableName = entityEntry.Entity.GetType().Name.Replace("Proxy", "");

                    if (entityEntry.State == EntityState.Modified)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).UpdatedBy = _loggedInUserId;
                        entityEntry.Property("CreatedOn").IsModified = false;
                        entityEntry.Property("CreatedBy").IsModified = false;

                        #region history
                        if (tablesName.Any(name => tableName == name))
                        {
                            if (tableName == "CaseNewsPaper" &&
                               entityEntry.Property("CaseStatus").CurrentValue is CaseStatus status &&
                               status == CaseStatus.Returned)
                            {
                                continue;
                            }
                            // Get changes EXCLUDING audit fields
                            var changes = entityEntry.Properties
                                .Where(p => !auditFields.Contains(p.Metadata.Name))
                                .Select(p => new
                                {
                                    Property = p.Metadata.Name,
                                    OriginalValue = p.OriginalValue,
                                    CurrentValue = p.CurrentValue
                                });

                            // Check if there are any meaningful changes
                            bool hasRealChanges = changes.Any(change =>
                            {
                                if (change.OriginalValue == null && change.CurrentValue == null)
                                    return false;
                                if (change.OriginalValue == null || change.CurrentValue == null)
                                    return true;
                                return change.OriginalValue.ToString() != change.CurrentValue.ToString();
                            });

                            // Skip history if only audit fields changed
                            if (!hasRealChanges)
                                continue;

                            if (((AuditEntity<Guid>)entityEntry.Entity).State == 0 && !tablesNameExpaxtionEdit.Any(name => tableName == name))
                            {
                                dynamic OriginalObj = new ExpandoObject();
                                dynamic CurrentObj = new ExpandoObject();
                                foreach (var change in changes)
                                {
                                    if (change.OriginalValue is not null && change.CurrentValue is not null)
                                    {
                                        if (change.OriginalValue.ToString() != change.CurrentValue.ToString())
                                        {
                                            AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                            AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                        }
                                    }
                                    else if (change.OriginalValue is not null || change.CurrentValue is not null)
                                    {
                                        if (change.OriginalValue is not null)
                                            AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                        if (change.CurrentValue is not null)
                                            AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                    }
                                }

                                string jsonStringOriginal = JsonSerializer.Serialize(OriginalObj);
                                string jsonStringCurrent = JsonSerializer.Serialize(CurrentObj);

                                Guid? caseId = null;
                                Guid? caseStageId = null;
                                Guid? caseNewsPaperId = null;

                                if (entityEntry.Entity.GetType().GetProperty("CaseId") != null)
                                {
                                    var caseIdValue = entityEntry.Entity.GetType()
                                        .GetProperty("CaseId")
                                        ?.GetValue(entityEntry.Entity) as Guid?;

                                    caseId = (caseIdValue.HasValue && caseIdValue.Value != Guid.Empty)
                                        ? caseIdValue
                                        : null;
                                }

                                if (entityEntry.Entity.GetType().GetProperty("CaseStageId") != null)
                                {
                                    var caseStageIdValue = entityEntry.Entity.GetType()
                                        .GetProperty("CaseStageId")
                                        ?.GetValue(entityEntry.Entity) as Guid?;

                                    caseStageId = (caseStageIdValue.HasValue && caseStageIdValue.Value != Guid.Empty)
                                        ? caseStageIdValue
                                        : null;
                                }

                                await _context.Histories.AddAsync(new _4EPlatform.Domain.Models.CaseModels.History
                                {
                                    TableName = tableName,
                                    RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                    Action = HistoryAction.Put,
                                    CaseId = tableName == "Case"
                                        ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                        : caseId,
                                    CaseStageId = tableName == "CaseStage"
                                        ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                        : caseStageId,
                                    OldValue = jsonStringOriginal,
                                    NewValue = jsonStringCurrent,
                                    CreatedBy = _loggedInUserId,
                                    CreatedOn = DateTime.Now,
                                    CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId

                                });
                            }
                            else if(!tablesNameExpaxtionEdit.Any(name => tableName == name))
                            {
                                var deleteChanges = entityEntry.Properties
                                    .Where(p => !auditFields.Contains(p.Metadata.Name))
                                    .Select(p => new
                                    {
                                        Property = p.Metadata.Name,
                                        OriginalValue = p.OriginalValue,
                                    });

                                dynamic OriginalObj = new ExpandoObject();
                                foreach (var change in deleteChanges)
                                {
                                    if (change.OriginalValue is not null)
                                    {
                                        AddProperty(OriginalObj, change.Property, change.OriginalValue);
                                    }
                                }

                                string jsonStringOriginal = JsonSerializer.Serialize(OriginalObj);

                                Guid? caseId = null;
                                Guid? caseStageId = null;
                                Guid? caseNewsPaperId = null;

                                if (entityEntry.Entity.GetType().GetProperty("CaseId") != null)
                                {
                                    var caseIdValue = entityEntry.Entity.GetType()
                                        .GetProperty("CaseId")
                                        ?.GetValue(entityEntry.Entity) as Guid?;

                                    caseId = (caseIdValue.HasValue && caseIdValue.Value != Guid.Empty)
                                        ? caseIdValue
                                        : null;
                                }

                                if (entityEntry.Entity.GetType().GetProperty("CaseStageId") != null)
                                {
                                    var caseStageIdValue = entityEntry.Entity.GetType()
                                        .GetProperty("CaseStageId")
                                        ?.GetValue(entityEntry.Entity) as Guid?;

                                    caseStageId = (caseStageIdValue.HasValue && caseStageIdValue.Value != Guid.Empty)
                                        ? caseStageIdValue
                                        : null;
                                }

                                await _context.Histories.AddAsync(new _4EPlatform.Domain.Models.CaseModels.History
                                {
                                    TableName = tableName,
                                    RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                    Action = HistoryAction.Delete,
                                    CaseId = tableName == "Case"
                                        ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                        : caseId,
                                    CaseStageId = tableName == "CaseStage"
                                        ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                        : caseStageId,
                                    OldValue = jsonStringOriginal,
                                    CreatedBy = _loggedInUserId,
                                    CreatedOn = DateTime.Now,
                                    CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId

                                });
                            }
                        }
                        #endregion
                    }

                    if (entityEntry.State == EntityState.Added)
                    {
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedOn = DateTime.Now;
                        ((AuditEntity<Guid>)entityEntry.Entity).CreatedBy = _loggedInUserId;

                        #region history
                        if (tablesName.Any(name => tableName == name))
                        {
                            if (tableName == "CaseNewsPaper" &&
                               entityEntry.Property("CaseStatus").CurrentValue is CaseStatus status &&
                               status == CaseStatus.Returned)
                            {
                                continue;
                            }
                            var changes = entityEntry.Properties.Select(p => new
                            {
                                Property = p.Metadata.Name,
                                CurrentValue = p.CurrentValue
                            });

                            dynamic CurrentObj = new ExpandoObject();
                            foreach (var change in changes)
                            {
                                if (change.CurrentValue is not null)
                                {
                                    AddProperty(CurrentObj, change.Property, change.CurrentValue);
                                }
                            }

                            string jsonStringCurrent = JsonSerializer.Serialize(CurrentObj);

                            Guid? caseId = null;
                            Guid? caseStageId = null;
                            Guid? caseNewsPaperId = null;

                            if (entityEntry.Entity.GetType().GetProperty("CaseId")?.GetValue(entityEntry.Entity) != null)
                            {
                                var caseIdValue = entityEntry.Entity.GetType()
                                    .GetProperty("CaseId")
                                    ?.GetValue(entityEntry.Entity) as Guid?;

                                caseId = (caseIdValue.HasValue && caseIdValue.Value != Guid.Empty)
                                    ? caseIdValue
                                    : null;
                            }

                            if (entityEntry.Entity.GetType().GetProperty("CaseStageId")?.GetValue(entityEntry.Entity) != null)
                            {
                                var caseStageIdValue = entityEntry.Entity.GetType()
                                    .GetProperty("CaseStageId")
                                    ?.GetValue(entityEntry.Entity) as Guid?;

                                caseStageId = (caseStageIdValue.HasValue && caseStageIdValue.Value != Guid.Empty)
                                    ? caseStageIdValue
                                    : null;
                            }
                            await _context.Histories.AddAsync(new _4EPlatform.Domain.Models.CaseModels.History
                            {
                                TableName = tableName,
                                RecordId = Guid.Parse(entityEntry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue.ToString()),
                                Action = HistoryAction.Post,
                                CaseId = tableName == "Case"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseId,
                                CaseStageId = tableName == "CaseStage"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseStageId,
                                NewValue = jsonStringCurrent,
                                CreatedBy = _loggedInUserId,
                                CreatedOn = DateTime.Now,
                                CaseNewsPaperId = tableName == "CaseNewsPaper"
                                    ? (Guid)entityEntry.Entity.GetType().GetProperty("Id")?.GetValue(entityEntry.Entity)
                                    : caseNewsPaperId
                            });
                        }
                        #endregion
                    }
                }

                if (_context.Database.CurrentTransaction == null)
                    BeginTransaction();

                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                Rollback();
                throw;
            }
        }

        #endregion

        void AddProperty(ExpandoObject expando, string propertyName, object value)
        {
            // Cast ExpandoObject to IDictionary to add properties dynamically
            var expandoDict = (IDictionary<string, object>)expando;
            expandoDict[propertyName] = value;
        }


    }
}
