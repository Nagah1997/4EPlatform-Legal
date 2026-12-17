using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.Setting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace _4EPlatForm.Infrastrucure.Context
{
    public class DefaultLitigantSettings
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? IdentityNumber { get; set; }
        public string? Template { get; set; }
        public bool IsBureau { get; set; }
    }
    public class ContextSeed
    {
        private static AppDBContext _dbContext;
        private static IServiceProvider _serviceProvider;
        public static void Seed(AppDBContext appDbContext, IServiceProvider serviceProvider)
        {
            _dbContext = appDbContext;
            //_dbContext.Database.EnsureCreated();
            _serviceProvider = serviceProvider;
            Litigant_SeedData();
            ExecutionProccesses_SeedData();
            LkCaseStatusType_SeedData();
            PleadingStage_SeedData();
            SettingCaseStage_SeedData();
            RegulatoryDuration_SeedData();
        }
        private static void Litigant_SeedData()
        {
            try
            {
                var configuration = _serviceProvider.GetRequiredService<IConfiguration>();

                var settings = configuration
                    .GetSection("DefaultLitigant")
                    .Get<DefaultLitigantSettings>();

                if (settings == null)
                    return;

                //_dbContext.Database.OpenConnection();
                try
                {
                    // ✅ Check if already exists
                    var exists = _dbContext.Litigants
                        .FirstOrDefault(x => x.PhoneNumber == settings.PhoneNumber);

                    if (exists == null)
                    {
                        var litigant = new Litigant
                        {
                            Id = settings.Id,
                            Name = settings.Name,
                            PhoneNumber = settings.PhoneNumber,
                            LKIdentityTypeId = settings.LKIdentityTypeId,
                            IdentityNumber = settings.IdentityNumber,
                            Template = settings.Template,
                            IsBureau = settings.IsBureau,
                            CreatedOn = DateTime.Now
                        };

                        _dbContext.Litigants.Add(litigant);

                    }
                    else
                    {
                        exists.Name = settings.Name;
                        exists.LKIdentityTypeId = settings.LKIdentityTypeId;
                        exists.IdentityNumber = settings.IdentityNumber;
                        exists.Template = settings.Template;
                        exists.IsBureau = settings.IsBureau;
                        exists.UpdatedOn = DateTime.Now;
                    }


                    _dbContext.SaveChanges();
                }
                finally
                {
                    //_dbContext.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }

        private static void ExecutionProccesses_SeedData()
        {
            try
            {

                string ExecutionProccessesJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "ExecutionProccesses_SeedData.json");

                var ExecutionProccesses = JsonConvert.DeserializeObject<List<ExecutionProccess>>(ExecutionProccessesJson);

                if (ExecutionProccesses != null && ExecutionProccesses.Any())
                    if (ExecutionProccesses != null && ExecutionProccesses.Any())
                    {
                        //_dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.ExectionProccesses.Any())
                            {
                                foreach (var LK_IdentityType in ExecutionProccesses)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.ExectionProccesses.AddRange(ExecutionProccesses);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingExecutionProccesses = _dbContext.ExectionProccesses.ToList();
                                var newExecutionProccesses = ExecutionProccesses
                                    .Where(na => !existingExecutionProccesses.Any(ea => ea.NameEn == na.NameEn))
                                    .ToList();

                                if (newExecutionProccesses.Any())
                                {
                                    foreach (var Agreement in newExecutionProccesses)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.ExectionProccesses.AddRange(newExecutionProccesses);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            //_dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }


        }
        private static void SettingCaseStage_SeedData()
        {
            try
            {

                string SettingCaseStagesJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "SettingCaseStage_SeedData.json");

                var SettingCaseStages = JsonConvert.DeserializeObject<List<SettingCaseStage>>(SettingCaseStagesJson);

                if (SettingCaseStages != null && SettingCaseStages.Any())
                    if (SettingCaseStages != null && SettingCaseStages.Any())
                    {
                        //_dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.SettingCaseStages.Any())
                            {
                                foreach (var LK_IdentityType in SettingCaseStages)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.SettingCaseStages.AddRange(SettingCaseStages);
                                _dbContext.SaveChanges();
                            }
                            else
                            {


                                var existingSettingCaseStages = _dbContext.SettingCaseStages.ToList();
                                foreach (var item in SettingCaseStages)
                                {
                                    var existing = existingSettingCaseStages
                                        .FirstOrDefault(x => x.Id == item.Id);

                                    if (existing == null)
                                    {
                                        // ➕ Add new
                                        item.CreatedOn = DateTime.Now;
                                        _dbContext.SettingCaseStages.Add(item);
                                    }
                                    else
                                    {
                                        // 🔄 Update existing
                                        existing.FormPleadingStageId = item.FormPleadingStageId;
                                        existing.ToPleadingStageId = item.ToPleadingStageId;

                                        _dbContext.SettingCaseStages.Update(existing);
                                        _dbContext.SaveChanges();

                                    }
                                }
                                var newSettingCaseStages = SettingCaseStages
                                .Where(na => !existingSettingCaseStages.Any(ea => ea.Id == na.Id))
                                .ToList();

                                if (newSettingCaseStages.Any())
                                {
                                    foreach (var Agreement in newSettingCaseStages)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.SettingCaseStages.AddRange(newSettingCaseStages);
                                    _dbContext.SaveChanges();
                                }
                            }

                        }
                        finally
                        {
                            //_dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }


        }
        private static void LkCaseStatusType_SeedData()
        {
            try
            {

                string LkCaseStatusJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "LkCaseStatus_SeedData.json");

                var LkCaseStatuses = JsonConvert.DeserializeObject<List<LkCaseStatus>>(LkCaseStatusJson);

                if (LkCaseStatuses != null && LkCaseStatuses.Any())
                    if (LkCaseStatuses != null && LkCaseStatuses.Any())
                    {
                        //_dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.LkCaseStatuses.Any())
                            {
                                foreach (var LK_IdentityType in LkCaseStatuses)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.LkCaseStatuses.AddRange(LkCaseStatuses);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingLkCaseStatuses = _dbContext.LkCaseStatuses.ToList();
                                var newLKLkCaseStatuses = LkCaseStatuses
                                    .Where(na => !existingLkCaseStatuses.Any(ea => ea.NameEn == na.NameEn))
                                    .ToList();

                                if (newLKLkCaseStatuses.Any())
                                {
                                    foreach (var Agreement in newLKLkCaseStatuses)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.LkCaseStatuses.AddRange(newLKLkCaseStatuses);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            //_dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }


        }
        private static void PleadingStage_SeedData()
        {
            try
            {

                string PleadingStageJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "PleadingStage_SeedData.json");

                var PleadingStages = JsonConvert.DeserializeObject<List<PleadingStage>>(PleadingStageJson);

                if (PleadingStages != null && PleadingStages.Any())
                    if (PleadingStages != null && PleadingStages.Any())
                    {
                        //_dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.PleadingStages.Any())
                            {
                                foreach (var LK_IdentityType in PleadingStages)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.PleadingStages.AddRange(PleadingStages);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingPleadingStages = _dbContext.PleadingStages.ToList();

                                foreach (var item in PleadingStages)
                                {
                                    var existing = existingPleadingStages
                                        .FirstOrDefault(x => x.Id == item.Id);

                                    if (existing == null)
                                    {
                                        // ➕ Add new
                                        item.CreatedOn = DateTime.Now;
                                        _dbContext.PleadingStages.Add(item);
                                    }
                                    else
                                    {
                                        // 🔄 Update existing
                                        existing.NameAr = item.NameAr;
                                        existing.NameEn = item.NameEn;
                                        existing.IsExecution = item.IsExecution;
                                        existing.pleadingType = item.pleadingType;

                                        _dbContext.PleadingStages.Update(existing);
                                        _dbContext.SaveChanges();

                                    }
                                }






                                var newPleadingStages = PleadingStages
                                    .Where(na => !existingPleadingStages.Any(ea => ea.NameEn == na.NameEn && ea.Id == na.Id))
                                    .ToList();

                                if (newPleadingStages.Any())
                                {
                                    foreach (var Agreement in newPleadingStages)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.PleadingStages.AddRange(newPleadingStages);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            //_dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }


        }
        private static void SeedLawsuitType()
        {
            try
            {

                string LawsuitType_SeedDataJson = File.ReadAllText("SeedData" + Path.DirectorySeparatorChar + "LawsuitType_SeedData.json");

                var LawsuitTypes = JsonConvert.DeserializeObject<List<LawsuitType>>(LawsuitType_SeedDataJson);

                if (LawsuitTypes != null && LawsuitTypes.Any())
                {
                    //_dbContext.Database.OpenConnection();
                    try
                    {
                        if (!_dbContext.LawsuitTypes.Any())
                        {
                            foreach (var request in LawsuitTypes)
                            {
                                request.CreatedOn = DateTime.Now;
                            }

                            _dbContext.LawsuitTypes.AddRange(LawsuitTypes);
                            _dbContext.SaveChanges();
                        }
                    }
                    finally
                    {
                        //_dbContext.Database.CloseConnection();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
        private static void RegulatoryDuration_SeedData()
        {
            try
            {

                string RegulatoryDurationsJson = File.ReadAllText(@"SeedData" + Path.DirectorySeparatorChar + "RegulatoryDuration_SeedData.json");

                var RegulatoryDurations = JsonConvert.DeserializeObject<List<RegulatoryDuration>>(RegulatoryDurationsJson);

                if (RegulatoryDurations != null && RegulatoryDurations.Any())
                    if (RegulatoryDurations != null && RegulatoryDurations.Any())
                    {
                        //_dbContext.Database.OpenConnection();
                        try
                        {
                            if (!_dbContext.RegulatoryDuration.Any())
                            {
                                foreach (var LK_IdentityType in RegulatoryDurations)
                                {
                                    LK_IdentityType.CreatedOn = DateTime.Now;
                                }

                                _dbContext.RegulatoryDuration.AddRange(RegulatoryDurations);
                                _dbContext.SaveChanges();
                            }
                            else
                            {
                                var existingRegulatoryDurations = _dbContext.RegulatoryDuration.ToList();
                                var newRegulatoryDurations = RegulatoryDurations
                                    .Where(na => !existingRegulatoryDurations.Any(ea => ea.Id == na.Id))
                                    .ToList();

                                if (newRegulatoryDurations.Any())
                                {
                                    foreach (var Agreement in newRegulatoryDurations)
                                    {
                                        Agreement.CreatedOn = DateTime.Now;
                                    }

                                    _dbContext.RegulatoryDuration.AddRange(newRegulatoryDurations);
                                    _dbContext.SaveChanges();
                                }
                            }
                        }
                        finally
                        {
                            //_dbContext.Database.CloseConnection();
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }


        }
    }
}


