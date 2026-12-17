using Hangfire;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.BackgroundJobs
{
    public class ResumptionOfTheRouteJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationClient _notificationClient;
        private readonly ILogger<ResumptionOfTheRouteJob> _logger;
        private readonly Guid _loggedInUser;

        public ResumptionOfTheRouteJob(
            IUnitOfWork unitOfWork,
            INotificationClient notificationClient,
            ILogger<ResumptionOfTheRouteJob> logger, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _notificationClient = notificationClient;
            _logger = logger;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        }

        // ============================================
        // Step 1: RecurringJob - يشتغل كل يوم 11:30
        // ============================================
        public async Task ScanAndScheduleEndingDurations(CancellationToken cancellationToken)
        {
            var today = DateTime.Now.Date;
            var endOfToday = today.AddDays(1).AddTicks(-1);
            _loggedInUser.ToString();
            // بيجيب بس IDs اللي المدة هتخلص النهارده + النوع ResumptionOfTheRoute
            var caseIds = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x =>
                    x.ToRegulatoryDuration.HasValue
                    && x.ToRegulatoryDuration.Value >= today
                    && x.ToRegulatoryDuration.Value <= endOfToday
                    && x.RegulatoryDuration != null
                    && x.RegulatoryDuration.regulatoryDurationType == RegulatoryDurationType.ResumptionOfTheRoute
                    && x.RegulatoryDurationId.HasValue)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            if (!caseIds.Any())
            {
                _logger.LogInformation("No cases with ResumptionOfTheRoute duration ending today");
                return;
            }

            _logger.LogInformation(
                "Found {Count} cases with ResumptionOfTheRoute duration ending today",
                caseIds.Count);
            Console.WriteLine($"Found cases with ResumptionOfTheRoute duration ending today{caseIds.SelectMany(a => a.ToString())}");

            // Schedule واحد بس يبعت بعد نص ساعة بكل ال IDs
            var scheduledTime = DateTime.Now.AddMinutes(180);

            BackgroundJob.Schedule<ResumptionOfTheRouteJob>(
                x => x.SendBatchResumptionNotifications(caseIds, CancellationToken.None),
                scheduledTime);

            _logger.LogInformation(
                "Scheduled batch resumption notification for {Count} cases at {ScheduledTime}",
                caseIds.Count, scheduledTime);
        }

        // ============================================
        // Step 2: الـ Scheduled Job - يشتغل بعد نص ساعة
        // يجيب كل ال Cases من ال DB تاني
        // يشيك تاني على كل واحدة
        // يجمع اللي تمت ويبعتهم مرة واحدة بـ List<NotificationsDTO>
        // ============================================
        public async Task SendBatchResumptionNotifications(
            List<Guid> caseIds,
            CancellationToken cancellationToken)
        {
            // نجيب كل ال Cases من ال DB ببيانات fresh
            var cases = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => caseIds.Contains(x.Id))
                .Include(x => x.RegulatoryDuration)
                .Include(x => x.CaseTeamMembers)
                .Include(x => x.CasePersons)
                    .ThenInclude(x => x.Litigant)
                .ToListAsync(cancellationToken);

            var notificationsList = new List<NotificationsDTO>();

            foreach (var caseEntity in cases)
            {
                // ═══════════════════════════════════════════
                // التشيك التاني - لو أي شيء اتغير → skip
                // ═══════════════════════════════════════════

                // هل المدة لسه منتهية؟ (لو اتزادت مش نبعتش)
                if (!caseEntity.ToRegulatoryDuration.HasValue
                    || caseEntity.ToRegulatoryDuration.Value > DateTime.Now)
                {
                    _logger.LogInformation(
                        "Case {CaseId}: ToRegulatoryDuration was extended to {NewDate}, skipping",
                        caseEntity.Id, caseEntity.ToRegulatoryDuration);
                    continue;
                }

                // هل النوع لسه ResumptionOfTheRoute؟
                if (caseEntity.RegulatoryDuration == null
                    || caseEntity.RegulatoryDuration.regulatoryDurationType != RegulatoryDurationType.ResumptionOfTheRoute)
                {
                    _logger.LogInformation(
                        "Case {CaseId}: RegulatoryDurationType changed, skipping",
                        caseEntity.Id);
                    continue;
                }

                // نجيب ال CaseStage الحالي
                var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsTracking(x => x.CaseId == caseEntity.Id
                        && x.CaseStageStatus == CaseStageStatus.Finished)
                    .OrderByDescending(x => x.CreatedOn)
                    .FirstOrDefaultAsync(cancellationToken);

                // نبني ال NotificationsDTO ونضيفه للـ List
                var notificationDto = BuildNotificationDTO(caseEntity, caseStage);

                if (notificationDto.Receivers.Any())
                {
                    notificationsList.Add(notificationDto);
                }
                else
                {
                    _logger.LogWarning(
                        "Case {CaseId}: No receivers found, skipping",
                        caseEntity.Id);
                }
            }

            // ═══════════════════════════════════════════
            // نبعت كل ال Notifications مرة واحدة
            // ═══════════════════════════════════════════
            if (notificationsList.Any())
            {
                await _notificationClient.SendDynamicNotifications(notificationsList, _loggedInUser);

                _logger.LogInformation(
                    "Sent {Count} resumption notifications successfully",
                    notificationsList.Count);
            }
            else
            {
                _logger.LogInformation("No valid notifications to send after verification");
            }
        }

        // ============================================
        // بناء الـ NotificationsDTO
        // ============================================
        private NotificationsDTO BuildNotificationDTO(
            Case caseModel,
            Domain.Models.CaseModels.CaseStage? caseStage)
        {
            List<string> receiversList = GetReceiversList(
                caseModel,
                new List<TeamMemberType>
                {
                TeamMemberType.LegalSupervisor,
                TeamMemberType.LegalSecretary
                },
                caseStage);
            var s = caseStage.CaseStageSessions
.SelectMany(session => session.SessionReport)
.OrderByDescending(report => report.CreatedOn)
.Select(report => report.CreatedOn)
.FirstOrDefault();
            List<DynamicFields> dynamicFields = GetDynamicFields(
                caseModel,
                 caseStage.CaseStageSessions
    .SelectMany(session => session.SessionReport)
    .OrderByDescending(report => report.CreatedOn)
    .Select(report => report.CreatedOn)
    .FirstOrDefault());

            return new NotificationsDTO()
            {
                DynamicFields = dynamicFields,
                Receivers = receiversList,
                ActionType = ActionType.ResumptionPeriodEnded,
                CaseId = caseModel.Id,
            };
        }

        private static List<string> GetReceiversList(
            Case caseModel,
            List<TeamMemberType> roles,
            Domain.Models.CaseModels.CaseStage? caseStage)
        {
            var oppositeStageType = caseStage != null
                ? caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution
                : StageTeamMemberType.Execution;

            return caseModel.CaseTeamMembers
                .Where(x => x.TeamMemberType != null
                    && roles.Contains(x.TeamMemberType.Value)
                    && x.UserId.HasValue
                    && x.IsActive
                    && x.StageTeamMemberType != oppositeStageType)
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();
        }

        private static List<DynamicFields> GetDynamicFields(
            Case caseModel,
            DateTime? judgmentDate)
        {
            var partiesText = string.Join("\n",
                caseModel.CasePersons
                    .Where(x => x.State != State.Deleted)
                    .Select(x => $"{x.CasePersonType switch
                    {
                        CasePersonType.Plaintiff => "المدعي",
                        CasePersonType.Defendant => "المدعى عليه",
                        CasePersonType.Others => "طرف ثالث",
                        _ => "أخرى"
                    }}: {x.Litigant?.Name}"));

            return new List<DynamicFields>()
        {
            new DynamicFields()
            {
                FieldTitle = "رقم القضية",
                FieldValue = caseModel.Code   ?? string.Empty
            },
            new DynamicFields()
            {
                FieldTitle = "الاطراف",
                FieldValue = partiesText  ?? string.Empty
            },
            new DynamicFields()
            {
                FieldTitle = "ملخص موضوع الدعوى",
                FieldValue = caseModel.SummaryOfTheLawsuit ?? string.Empty
            },
            new DynamicFields()
            {
                FieldTitle = "تاريخ الشطب",
                FieldValue = judgmentDate?.ToString("dd/MM/yyyy") ?? string.Empty
            },
            new DynamicFields()
            {
                FieldTitle = "تاريخ الحدث",
                FieldValue = DateTime.Now.ToString("dd/MM/yyyy")   ?? string.Empty
            },
            new DynamicFields()
            {
                FieldTitle = "وقت الحدث",
                FieldValue = DateTime.Now.ToString("hh:mm tt")   ?? string.Empty
            }
        };
        }
    }
}
