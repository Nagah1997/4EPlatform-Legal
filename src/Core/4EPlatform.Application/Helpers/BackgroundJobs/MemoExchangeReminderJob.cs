using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.BackgroundJobs
{
    public class MemoExchangeReminderJob
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;

        public MemoExchangeReminderJob(IUnitOfWork unitOfWork, INotificationClient notificationClient, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        public async Task ExecuteAsync()
        {
            var targetDate = DateTime.Now.Date.AddDays(7);

            var sessions = await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(x => x.sessionStatus == SessionStatus.InProgress
                    && x.DateExchangeMemo != null
                    && x.DateExchangeMemo.Value.Date == targetDate)
                .Include(x => x.CaseStage)
                    .ThenInclude(cs => cs.Case)
                        .ThenInclude(c => c.CaseTeamMembers)
                .Include(x => x.CaseStage)
                    .ThenInclude(cs => cs.Case)
                        .ThenInclude(c => c.CasePersons)
                            .ThenInclude(p => p.Litigant)
                .ToListAsync();

            List<NotificationsDTO> notifications = new List<NotificationsDTO>();

            foreach (var session in sessions)
            {
                var caseModel = session.CaseStage?.Case;


                if (caseModel == null) continue;

                var oppositeStageType = session.CaseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;

                var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

                var receiversList = caseModel.CaseTeamMembers
                    .Where(x => (x.TeamMemberType == TeamMemberType.LegalStudy || x.TeamMemberType == TeamMemberType.Legalparticipant || x.TeamMemberType == TeamMemberType.LegalCertified || x.TeamMemberType == TeamMemberType.LegalSupervisor || x.TeamMemberType == TeamMemberType.LegalSecretary)
                    && x.UserId.HasValue && x.IsActive && x.StageTeamMemberType != oppositeStageType)
                    .Select(x => x.UserId.Value.ToString())
                    .Distinct()
                    .ToList();

                if (!receiversList.Any()) continue;

                var DynamicFields = new List<DynamicFields>()
                {
                    new DynamicFields()
                    {
                        FieldTitle = "رقم القضية",
                        FieldValue = caseModel.Code
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "الاطراف",
                        FieldValue = partiesText
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "ملخص موضوع الدعوى",
                        FieldValue = caseModel.SummaryOfTheLawsuit ?? string.Empty
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "موعد إغلاق تبادل المذكرات",
                        FieldValue = session.DateExchangeMemo?.ToString("dd/MM/yyyy hh:mm tt") ?? string.Empty
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "موعد الجلسة القادمة",
                        FieldValue = session.SessionDate.ToString("dd/MM/yyyy hh:mm tt")
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "تاريخ الحدث",
                        FieldValue = DateTime.Now.ToString("dd/MM/yyyy")
                    },
                    new DynamicFields()
                    {
                        FieldTitle = "وقت الحدث",
                        FieldValue = DateTime.Now.ToString("hh:mm tt")
                    }
                };

                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = DynamicFields,
                    Receivers = receiversList,
                    ActionType = ActionType.MemoExchangeClosingReminder,
                    CaseId = caseModel.Id,
                };
                notifications.Add(NotificationReq);

            }

            await _notificationClient.SendDynamicNotifications(notifications, _loggedInUser);

        }

    }
}
