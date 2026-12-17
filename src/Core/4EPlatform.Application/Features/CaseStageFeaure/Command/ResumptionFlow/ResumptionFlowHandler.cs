using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Domain.Models.LookUps;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ResumptionFlow
{
    public class ResumptionFlowHandler : IRequestHandler<ResumptionFlowCommand, Result<ResumptionFlowResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;


        public ResumptionFlowHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, INotificationClient notificationClient,
            IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _shareLocalizer = shareLocalizer;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        }

        /// <summary>
        /// Resumes the legal process flow for a case after a suspension period, updating the case stage status and resetting team member progress.
        /// </summary>
        public async Task<Result<ResumptionFlowResponse>> Handle(ResumptionFlowCommand request, CancellationToken cancellationToken)
        {
            var Validator = new ResumptionFlowRequestValidator(_shareLocalizer);
            var validationResult = await Validator.ValidateAsync(request.Request);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(x => x.ErrorMessage).ToList()));
            var Case = await _unitOfWork.Repository<Case>()
                                              .GetAllAsTracking(x => x.Id == request.Request.CaseId)
                                              .Include(x => x.CaseStages.Where(x => x.Id == request.Request.CaseStageId))
                                              .FirstOrDefaultAsync();
            if (Case is null)
                return Result.NotFound(_shareLocalizer["CaseNotFound"]);

            var CaseStage = Case.CaseStages.FirstOrDefault();

            if (CaseStage is null)
                return Result.NotFound(_shareLocalizer["CaseStageNotFound"]);

            if (CaseStage.IsClaimed != request.Request.IsClaimed)
                return Result.Unavailable(_shareLocalizer["InvalidClaimedStatus"]);

            if (!CaseStage.IsDeletion)
                return Result.Unavailable(_shareLocalizer["IsResumtionFlow"]);



            if (CaseStage.IsClaimed == false)
            {

                CaseStage.CaseStageStatus = CaseStageStatus.Inprogress;
                CaseStage.FinishedDate = null;

                Case.CaseStatus = CaseStatus.UnderFollowUp;

                var RegularityDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                                                          .GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes)
                                                          .FirstOrDefaultAsync();

                CaseStage.RegulatoryDurationId = RegularityDuration?.Id;
                Case.RegulatoryDurationId = RegularityDuration?.Id;

                Case.FromRegulatoryDuration = DateTime.Now;
                Case.ToRegulatoryDuration = request.Request.Session?.DateExchangeMemo;

                var SessionEntity = new Domain.Models.SessionModels.CaseStageSession()
                {
                    CaseStageId = CaseStage.Id,
                    DateExchangeMemo = request.Request.Session?.DateExchangeMemo,
                    SessionDate = request.Request.Session.SessionDate,
                    SessionTime = request.Request.Session.SessionTime,
                    SourceType = SourceType.Rival,
                    sessionStatus = SessionStatus.InProgress,
                    JudgementName = request.Request.Session.JudgeName
                };
                await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().AddAsync(SessionEntity);

                if (CaseStage.IsExecution)
                    Case.ExecutionStatus = ExecutionStatus.AwaitingSession;
                else
                    Case.PleadingStatus = PleadingStatus.AwaitingSession;



                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CaseStage);
                await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().UpdateAsync(Case);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                Console.WriteLine($"CaseStage.Id: {CaseStage.Id}, CaseStage.CaseId: {CaseStage.CaseId}, CaseStage.Index: {CaseStage.Index}");

                var partiesText = string.Join("\n", Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

                var receiversList = Case.CaseTeamMembers
                                       .Where(x => (x.TeamMemberType == TeamMemberType.LegalStudy || x.TeamMemberType == TeamMemberType.LegalSecretary || x.TeamMemberType == TeamMemberType.LegalSupervisor)
                                       && x.UserId.HasValue && x.IsActive)
                                       .Select(x => x.UserId.Value.ToString())
                                       .Distinct()
                                       .ToList();

                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                       new DynamicFields()
                        {FieldTitle = "رقم القضية",FieldValue = Case.Code.ToString() ?? "لا يوجد"},
                        new DynamicFields()
                        {FieldTitle = "الاطراف",FieldValue = partiesText?? "لا يوجد"},

                        new DynamicFields()
                        {FieldTitle = "ملخص موضوع الدعوى",FieldValue = Case.SummaryOfTheLawsuit ?? "لا يوجد"},
                        new DynamicFields()
                        {FieldTitle = "موعد إغلاق تبادل المذكرات",FieldValue =request.Request.Session.DateExchangeMemo?.ToString("dd/MM/yyyy hh:mm tt") ?? "لا يوجد"},

                        new DynamicFields()
                        {FieldTitle = "موعد الجلسة القادمة",
                                FieldValue = request.Request.Session.SessionDate.ToString("dd/MM/yyyy") + " " +DateTime.Today.Add(request.Request.Session.SessionTime).ToString("hh:mm tt")
                        },

                        new DynamicFields { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy")?? "لا يوجد" },
                        new DynamicFields { FieldTitle = "وقت الحدث", FieldValue = DateTime.Now.ToString("hh:mm tt")?? "لا يوجد" },
                    },
                    Receivers = receiversList,
                    ActionType = ActionType.OpponentRequestedResumption,
                    CaseId = Case.Id

                };
                Console.WriteLine($"Create Notification DTO NotificationReq: {NotificationReq}, Receivers: {string.Join(", ", NotificationReq.Receivers)}");
                try
                {
                    await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending notification: {ex.Message}");
                }
                return Result.Success(new ResumptionFlowResponse(), _shareLocalizer["UpdatedSuccessfully"]);
            }
            else
            {


                var PleadingStageEntity = await _unitOfWork.Repository<PleadingStage>()
                                                                .GetAllAsTracking(x => x.pleadingType == pleadingType.RequestToResume)
                                                                .FirstOrDefaultAsync();
                if (PleadingStageEntity is null)
                    return Result.NotFound(_shareLocalizer["PleadingStageNotFound"]);

                var code = CodeGeneratorHelper.GenerateCode();

                var CaseStageEntity = new Domain.Models.CaseModels.CaseStage()
                {
                    CaseId = Case.Id,
                    CaseNumber = request.Request.CaseNumber,
                    IsClaimed = request.Request.IsClaimed,
                    IsExecution = request.Request.IsExecution,
                    ParentCaseStageId = null,
                    CaseStageStatus = CaseStageStatus.Inprogress,
                    LKPleadingStageId = PleadingStageEntity.Id,
                    LkCaseStatusId = PleadingStageEntity.LKCaseStatusId,
                    Index = (CaseStage.Index) + 1
                };
                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(CaseStageEntity);


                var LegalStudy = new CaseTeamMember();

                if (request.Request.IsExecution)
                    LegalStudy = Case.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive
                                                                        && x.teamMemberChangeType == TeamMemberChangeType.Main && x.StageTeamMemberType != StageTeamMemberType.Pleading)
                                                     .FirstOrDefault();

                LegalStudy = Case.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive
                                                                        && x.teamMemberChangeType == TeamMemberChangeType.Main && x.StageTeamMemberType != StageTeamMemberType.Execution)
                                                 .FirstOrDefault();
                if (LegalStudy == null)
                    return Result.NotFound(_shareLocalizer["LegalStudyNotFound"]);

                LegalStudy.CaseMemberProgress = CaseMemberProgress.InProgress;


                if (CaseStage.IsExecution)
                    Case.ExecutionStatus = ExecutionStatus.SubmitRequest;
                else
                    Case.PleadingStatus = PleadingStatus.SubmitRequest;


                Case.CaseStatus = CaseStatus.UnderPreparation;


                CaseStage.RegulatoryDurationId = null;
                Case.FromRegulatoryDuration = null;
                Case.ToRegulatoryDuration = null;

                await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudy);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                Console.WriteLine($"CaseStageEntity.Id: {CaseStageEntity.Id}, CaseStageEntity.CaseId: {CaseStageEntity.CaseId}, CaseStageEntity.Index: {CaseStageEntity.Index}");


                var partiesText = string.Join("\n", Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

                var receiversList = Case.CaseTeamMembers
                                       .Where(x => (x.TeamMemberType == TeamMemberType.LegalStudy || x.TeamMemberType == TeamMemberType.LegalSecretary || x.TeamMemberType == TeamMemberType.LegalSupervisor)
                                       && x.UserId.HasValue && x.IsActive)
                                       .Select(x => x.UserId.Value.ToString())
                                       .Distinct()
                                       .ToList();

                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                       new DynamicFields()
                        {FieldTitle = "رقم القضية",FieldValue = Case.Id.ToString() ??"لا يوجد"},
                        new DynamicFields()
                        {FieldTitle = "الاطراف",FieldValue = partiesText??"لا يوجد"},

                        new DynamicFields()
                        {FieldTitle = "ملخص موضوع الدعوى",FieldValue = Case.SummaryOfTheLawsuit ??"لا يوجد"},
                        new DynamicFields()
                        {FieldTitle = "موعد إغلاق تبادل المذكرات",FieldValue =request.Request.Session?.SessionDate.ToString("dd/MM/yyyy hh:mm tt") ??"لا يوجد"},

                        new DynamicFields()
                        {FieldTitle = "موعد الجلسة القادمة",FieldValue =request.Request.Session?.SessionDate.ToString("dd/MM/yyyy hh:mm tt") ??"لا يوجد"},

                        new DynamicFields { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy")??"لا يوجد" },
                        new DynamicFields { FieldTitle = "وقت الحدث", FieldValue = DateTime.Now.ToString("hh:mm tt") ??"لا يوجد"},
                    },
                    Receivers = receiversList,
                    ActionType = ActionType.OpponentRequestedResumption,
                    CaseId = Case.Id

                };
                Console.WriteLine($"Create Notification DTO NotificationReq: {NotificationReq}, Receivers: {string.Join(", ", NotificationReq.Receivers)}");
                try
                {
                    await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error sending notification: {ex.Message}");
                }
                return Result.Success(new ResumptionFlowResponse(), _shareLocalizer["UpdatedSuccessfully"]);
            }
        }
    }
}
