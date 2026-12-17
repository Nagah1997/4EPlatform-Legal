using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;
using _4EPlatform.Domain;
namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.EndRegulatoryDurtion
{
    public class EndRegulatoryDurtionHandler : IRequestHandler<EndRegulatoryDurtionCommand, Result<EndRegulatoryDurtionResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> shareLocalizer;
        private readonly Guid _loggedInUser;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;

        public EndRegulatoryDurtionHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, IHttpContextAccessor _httpContextAccessor, ILoginUserValidation loginUserValidation, INotificationClient notificationClient)
        {
            this.unitOfWork = unitOfWork;
            this.shareLocalizer = shareLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
        }

        /// <summary>
        /// Ends the regulatory duration period for a case stage and updates the case stage status accordingly.
        /// </summary>
        public async Task<Result<EndRegulatoryDurtionResponse>> Handle(EndRegulatoryDurtionCommand request, CancellationToken cancellationToken)
        {
            var caseEntity = await unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.request.CaseId)
                .Include(c => c.CaseTeamMembers)
                .Include(c => c.CasePersons).ThenInclude(p => p.Litigant)
                .Include(x=>x.RegulatoryDuration)
                .Include(x => x.CaseStages.OrderBy(x=>x.CreatedOn))
                .FirstOrDefaultAsync(cancellationToken);
            if (caseEntity == null)
            {
                return Result<EndRegulatoryDurtionResponse>.Error(shareLocalizer["CaseNotFound"]);
            }
            var judgmentDate = caseEntity.FromRegulatoryDuration;

            caseEntity.ToRegulatoryDuration = null;
            caseEntity.FromRegulatoryDuration = null;
            caseEntity.RegulatoryDurationId = null;
            await unitOfWork.Repository<Case>().UpdateAsync(caseEntity);


           var caseStage = caseEntity.CaseStages.FirstOrDefault(x=> x.CaseStageStatus == CaseStageStatus.Inprogress);
            
            
            if (caseEntity.RegulatoryDuration.regulatoryDurationType== RegulatoryDurationType.ObjectionPeriod)
               await SendObjectionPeriodEndedNotification(caseEntity, judgmentDate, caseStage);
           
            else if (caseEntity.RegulatoryDuration.regulatoryDurationType == RegulatoryDurationType.ResumptionOfTheRoute)
                await SendResumptionOfTheRouteNotification(caseEntity,judgmentDate, caseStage);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();
            return Result<EndRegulatoryDurtionResponse>.Success(new EndRegulatoryDurtionResponse(), shareLocalizer["UpdatedSuccessfully"]);

        }

        private async Task SendObjectionPeriodEndedNotification(Case caseModel, DateTime? judgmentDate, Domain.Models.CaseModels.CaseStage? caseStage)
        {
            List<string> receiversList =
                GetReceiversList(caseModel,
                new List<TeamMemberType> {
               
                    TeamMemberType.LegalRepresntor,
                    TeamMemberType.LegalSupervisor,
                    TeamMemberType.LegalSecretary
                }
                ,caseStage);

            List<DynamicFields> DynamicFields = GetDynamicFields(caseModel, judgmentDate);

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = receiversList,
                ActionType = ActionType.ObjectionPeriodEnded,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }
        private async Task SendResumptionOfTheRouteNotification(Case caseModel, DateTime? DeletionDate, Domain.Models.CaseModels.CaseStage? caseStage)
        {
            List<string> receiversList =
                           GetReceiversList(caseModel,
                           
                           new List<TeamMemberType> {
                    
                               TeamMemberType.LegalSupervisor,
                    
                               TeamMemberType.LegalSecretary
                           }
                           , caseStage);
            List<DynamicFields> DynamicFields = GetDynamicFields(caseModel, DeletionDate);

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = receiversList,
                ActionType = ActionType.ResumptionPeriodEnded,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }

        private static List<string> GetReceiversList(Case caseModel, List<TeamMemberType> roles, Domain.Models.CaseModels.CaseStage? caseStage)
        {
            var oppositeStageType = caseStage != null ? caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution : StageTeamMemberType.Execution;

            var receiversList = caseModel.CaseTeamMembers
                .Where(x => x.TeamMemberType!=null&&roles.Contains(x.TeamMemberType.Value)
                && x.UserId.HasValue && x.IsActive && x.StageTeamMemberType != oppositeStageType)
                .Select(x => x.UserId!= null ? x.UserId.Value.ToString() : Guid.Empty.ToString())
                .Distinct()
                .ToList();
            return receiversList;
        }

        private static List<DynamicFields> GetDynamicFields(Case caseModel, DateTime? DeletionDate )
        {
            var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

            return new List<DynamicFields>()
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
                    FieldTitle = "تاريخ الشطب",
                    FieldValue = DeletionDate?.ToString("dd/MM/yyyy") ?? string.Empty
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
        }
    }
}
