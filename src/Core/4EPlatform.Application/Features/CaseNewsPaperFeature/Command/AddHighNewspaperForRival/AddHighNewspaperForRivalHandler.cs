using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival.validator;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;
using _4EPlatform.Domain;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival
{
    public class AddHighNewspaperForRivalHandler : IRequestHandler<AddHighNewspaperForRivalCommand, Result<AddHighNewspaperForRivalResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IWebHostEnvironment _hosting;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;

        public AddHighNewspaperForRivalHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, 
            IWebHostEnvironment hosting, INotificationClient notificationClient, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _hosting = hosting;
            _notificationClient = notificationClient;
            _loggedInUser =  LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        }
        /// <summary>
        ///  this Handler Validates the request and case existence, then creates and persists a new CaseNewsPaper memo entity linked to the given case,
        ///  returning the new memo's ID on success.
        /// </summary>
        /// <returns>Task<Result<AddHighNewspaperForRivalResponse>></returns>
        /// <exception cref="InvalidOperationException"></exception>
        ///
        ///
        public async Task<Result<AddHighNewspaperForRivalResponse>> Handle(AddHighNewspaperForRivalCommand request, CancellationToken cancellationToken)
        {
            var ValidateCase = await new AddMemoForRivalRequestValidator(_stringLocalizer).ValidateAsync(request.Request, cancellationToken);

            if (!ValidateCase.IsValid)
                return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));

            var CaseEntity = await _unitOfWork.Repository<Case>()
                                              .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.CaseStatus == CaseStatus.AwaitingOpponentObjection)
                                              .Include(c => c.CaseTeamMembers)
                                              .Include(c => c.CasePersons).ThenInclude(p => p.Litigant)
                                              .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity is null)
                return Result.NotFound(_stringLocalizer["CaseNotFound"]);


            //var PleadindstageEntity = await _unitOfWork.Repository<PleadingStage>()
            //                                       .GetAllAsTracking(x => x.Id == request.Request.PleadingStageId && x.pleadingType == pleadingType.High)
            //                                       .FirstOrDefaultAsync();
            //if (PleadindstageEntity == null)
            //    return Result.NotFound(_stringLocalizer["NotFound"]);

            var PleadindstageEntity = await _unitOfWork.Repository<PleadingStage>()
                                                       .GetAllAsNoTracking(x => x.pleadingType == pleadingType.High && x.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                                                       .FirstOrDefaultAsync();
            if (PleadindstageEntity == null)
                return Result.NotFound(_stringLocalizer["PleadingStageNotFound"]);

            if (DateTime.Now >= CaseEntity.ToRegulatoryDuration)
                return Result.Unavailable(_stringLocalizer["InvalidRegulatoryDuration"]);

            var previousCaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                                     .GetAllAsTracking(x => x.CaseId == request.Request.CaseId
                                                                                             && x.IsExecution == request.Request.IsExecution
                                                                                             && x.CaseStageStatus == CaseStageStatus.Finished)
                                                     .OrderByDescending(x => x.Index)
                                                     .FirstOrDefaultAsync();
            if (previousCaseStage == null)
                return Result.NotFound(_stringLocalizer["NotFoundPreviosCaseStage"]);
          //  var code = CodeGeneratorHelper.GenerateCode();
            var CaseStageEntity = new Domain.Models.CaseModels.CaseStage()
            {
                IsClaimed = false,
                LKPleadingStageId = PleadindstageEntity.Id,
                LkCaseStatusId = PleadindstageEntity.LKCaseStatusId,
                IsExecution = request.Request.IsExecution,
                ParentCaseStageId = null,
                CaseId = CaseEntity.Id,
                CaseStageStatus = CaseStageStatus.Inprogress,
                CaseNumber = request.Request.Code,
                Index = previousCaseStage.Index + 1
            };

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(CaseStageEntity);
            await _unitOfWork.SaveChangesAsync();

            //if (request.Request.IsExecution == true)
            //{
            //    var RegularDuration = await _unitOfWork.Repository<RegulatoryDuration>()
            //                                           .GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.ObjectionPeriod)
            //                                           .FirstOrDefaultAsync();
            //    if (RegularDuration == null)
            //        return Result.NotFound(_stringLocalizer["RegularDurationNotFound"]);

            //    CaseStageEntity.RegulatoryDurationId = RegularDuration.Id;
            //}

         

            var Session = new Domain.Models.SessionModels.CaseStageSession
            {
                CaseStageId = CaseStageEntity.Id,
                SessionDate = request.Request.SessionDate,
                SessionTime = request.Request.SessionTime,
                JudgementName = request.Request.JudgeName,
                DateExchangeMemo = request.Request.DateExchangeMemo,
                sessionStatus = SessionStatus.InProgress,
                SourceType = SourceType.Rival,
            };

            await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().AddAsync(Session);
            await _unitOfWork.SaveChangesAsync();

            var oppositeStageType = CaseStageEntity.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;
            var LegalStudyTeamMember = CaseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main 
                                                                                        && x.StageTeamMemberType != oppositeStageType)
                                                                 .FirstOrDefault();

            if (LegalStudyTeamMember is null)
                return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

            var filePath = await Upload.UploadFileSmartAsync(request.Request.Attachment, _hosting, "CaseStageDocs");

            var NewspaperForRival = new CaseNewsPaper
            {
                CaseId = request.Request.CaseId,
                CaseStageId = CaseStageEntity.Id,
                CaseStageSessionId = Session.Id,
                FilePath = filePath,

                SourceType = SourceType.Rival,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                FieldContained = request.Request.FieldContained,
                CaseTeamMemberId = LegalStudyTeamMember.Id,
                CaseStatus = CaseStatus.UnderStudy,
            };

            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperForRival);


            LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);



            previousCaseStage.CaseStageStatus = CaseStageStatus.Finished;
            previousCaseStage.FinishedDate = DateTime.Now;

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(previousCaseStage);


            await ApplyReceivingRulingDurationAsync(CaseEntity,cancellationToken);
            UpateCaseStatusAndUpatePleadingOrExecutionStatus(CaseEntity, CaseStageEntity);

            await _unitOfWork.Repository<Case>().UpdateAsync(CaseEntity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

           
           await SendOpponentObjectionSubmittedNotification(CaseEntity, CaseStageEntity,Session);
           
            return Result.Success(new AddHighNewspaperForRivalResponse() { MemoId = NewspaperForRival.Id }, _stringLocalizer["AddedSuccessfully"]);
        }

        private async Task SendOpponentObjectionSubmittedNotification(Case caseModel, Domain.Models.CaseModels.CaseStage caseStage, Domain.Models.SessionModels.CaseStageSession session)
        {
            var oppositeStageType = caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;

            var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

            var receiversList = caseModel.CaseTeamMembers
                .Where(x => (x.TeamMemberType == TeamMemberType.LegalStudy || x.TeamMemberType == TeamMemberType.LegalSecretary || x.TeamMemberType == TeamMemberType.LegalSupervisor)
                && x.UserId.HasValue && x.IsActive && x.StageTeamMemberType != oppositeStageType)
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();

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
                ActionType = ActionType.OpponentObjectionSubmitted,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }


        private async Task ApplyReceivingRulingDurationAsync(Case @case, CancellationToken cancellationToken)
        {
            var duration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (duration is null) return;

            @case.RegulatoryDurationId = duration.Id;
            @case.FromRegulatoryDuration = @case.FromRegulatoryDuration;
            @case.ToRegulatoryDuration = DateTime.Now.AddDays((double)duration.NumberOfDays);
        }
        private static void UpateCaseStatusAndUpatePleadingOrExecutionStatus(Case @case, Domain.Models.CaseModels.CaseStage CaseStage)
        {
            if (CaseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.AwaitingSession;
            else
                @case.PleadingStatus = PleadingStatus.AwaitingSession;


            @case.CaseStatus = CaseStatus.UnderFollowUp;
        }

    }
}
