using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;
using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddContestImplementation
{
    public class AddContestImplementationHandler(IUnitOfWork _unitOfWork,
            ITeamMemberRefeeral _teamMemberReferral,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor,
        IWebHostEnvironment _hosting,
        INotificationClient _notificationClient,
        IUserClient _userClient,
        IHttpContextAccessor httpContextAccessor)
        : IRequestHandler<AddContestImplementationCommand, Result<AddContestImplementationResponse>>
    {
        /// <summary>
        /// Handles adding a new "Contest Implementation" case stage.
        /// 
        /// The behavior varies based on the SourceType:
        /// 
        /// - If SourceType is BOG (Board of Grievances):
        ///   • Creates a case stage for contest implementation.
        ///   • Adds a related newspaper record.
        ///   • Verifies the existence of an active Legal Study team member.
        ///     - If not found → returns error.
        ///     - If found → updates their progress to "InProgress".
        ///   • Adds a case referral with notes.
        /// 
        /// - If SourceType is not BOG (e.g., opponents):
        ///   • Creates a case stage.
        ///   • Adds a session with provided session details.
        /// 
        /// Finally:
        /// • The case stage is saved with all related entities.
        /// • Returns the created CaseStageId upon success.
        /// </summary>
        /// 
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        public async Task<Result<AddContestImplementationResponse>> Handle(AddContestImplementationCommand request, CancellationToken cancellationToken)
        {
            try
            {
                #region validation
                var validator = new AddContestImplementationValidator(_sharedLocalizer, _unitOfWork);
                var validation = validator.Validate(request.Request);
                if (!validation.IsValid)
                    return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
                #endregion
                var caseModel = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                    .GetAllAsTracking(x => x.Id == request.Request.CaseId)
                    .Include(a => a.CaseTeamMembers)
                    .Include(a => a.CasePersons).ThenInclude(p => p.Litigant)
                    .FirstOrDefault();

                Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

                var LegalRepresntor = caseModel.CaseTeamMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.LegalRepresntor && _loggedInUser == x.UserId).FirstOrDefault();

                if (LegalRepresntor == null)
                    return Result<AddContestImplementationResponse>.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);

                var caseStage = new Domain.Models.CaseModels.CaseStage();
                // لو الديوان (طلب منازعة تنفيذ  ) : منازعة تنفيذ
                var pleadingType = request.Request.SourceType == SourceType.BOG
                    ? Domain.pleadingType.RequestToContestImplementation
                    : Domain.pleadingType.Implement;
                var pleadingStage = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.pleadingType == pleadingType).FirstOrDefault();


                // map case stage
                var index = caseModel.CaseStages.OrderByDescending(x => x.Index).Select(x => x.Index).FirstOrDefault() ?? 0;
                // set all isexcution stages finshed after add new
                var lastStage = caseModel.CaseStages.Where(x => x.IsExecution).ToList();
                lastStage.ForEach(x => x.CaseStageStatus = CaseStageStatus.Finished);
                MapCaseStage(caseStage, request.Request, pleadingStage, index);
                caseModel.CaseStages.Add(caseStage);

                var study = caseModel.CaseTeamMembers
                       .Where(x => x.IsActive && x.teamMemberChangeType == TeamMemberChangeType.Main &&
                       x.TeamMemberType == TeamMemberType.LegalStudy &&
                       x.StageTeamMemberType != StageTeamMemberType.Pleading).FirstOrDefault();

                if (study == null)
                {
                    return Result<AddContestImplementationResponse>.Error(_sharedLocalizer["StudyNotFound"]);
                }
                study.CaseMemberProgress = CaseMemberProgress.InProgress;

                if (request.Request.SourceType == SourceType.BOG)
                {
                    if (request.Request.Notes != null)
                        await AddCaseReferralAsync(caseModel, request.Request, request.Request.CaseId, _loggedInUser);

                    LegalRepresntor.CaseMemberProgress = CaseMemberProgress.Finished;

                    caseModel.ExecutionStatus = ExecutionStatus.SubmitRequest;
                }
                else
                {
                    await AddCaseNewsPaperAsync(caseStage, request.Request, study);

                    await AddsessionAsync(caseStage, request.Request);

                    caseModel.ExecutionStatus = ExecutionStatus.AwaitingSession;

                    await ApplyReceivingRulingDurationAsync(caseModel, request.Request.DateExchangeMemo, cancellationToken);


                }

                if (request.Request.Code != null)
                    caseModel.Code = request.Request.Code;

                await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().UpdateAsync(caseModel);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                await SendDynamicNotifications(caseModel, caseStage);

                return Result<AddContestImplementationResponse>.Success(new AddContestImplementationResponse() { CaseStageId = caseStage.Id }, _sharedLocalizer["AddedSuccessfully"]);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task SendDynamicNotifications(Case caseModel, Domain.Models.CaseModels.CaseStage caseStage)
        {
            var teammeberUserIds = caseModel.CaseTeamMembers.Where(x => x.UserId.HasValue&& x.StageTeamMemberType != StageTeamMemberType.Pleading).Select(a => new { UserId = a.UserId.Value, a.TeamMemberType }).ToList();

            var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

            var receiversList = caseModel.CaseTeamMembers
                .Where(x => (x.TeamMemberType == TeamMemberType.LegalSupervisor || x.StageTeamMemberType == StageTeamMemberType.Execution || x.StageTeamMemberType == StageTeamMemberType.All)
                && x.UserId.HasValue && x.IsActive)
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();

            if (!receiversList.Any())
                receiversList = teammeberUserIds.Select(x => x.UserId.ToString()).ToList(); // Fallback if execution team empty

            var DynamicFields = new List<DynamicFields>()
                    {
                        new DynamicFields()
                        {
                            FieldTitle = "رقم القضية",
                            FieldValue = caseModel.Code
                        },
                        new DynamicFields()
                        {
                            FieldTitle = "رقم طلب التنفيذ",
                            FieldValue = caseStage.CaseNumber ?? string.Empty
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
                ActionType = ActionType.StartExecution,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }

        private void MapCaseStage(Domain.Models.CaseModels.CaseStage stage,
            AddContestImplementationRequest request, Domain.Models.LookUps.PleadingStage lKPleadingStage, int index)
        {




            stage.LKPleadingStageId = lKPleadingStage.Id;
            stage.LkCaseStatusId = lKPleadingStage.LKCaseStatusId;
            stage.CaseStageStatus = CaseStageStatus.Inprogress;
            stage.Index = index > 0 ? index + 1 : 0;
            stage.IsExecution = true;
            stage.CaseStageType = CaseStageType.Main;
            stage.CaseNumber = request.Code;
            stage.IsClaimed = request.SourceType == SourceType.BOG ? true : false;
            stage.CourtAreaId = request.CourtAreaId;
            stage.JudgeName = request.JudgementName;

        }
        private async Task AddsessionAsync(
         Domain.Models.CaseModels.CaseStage stage,
          AddContestImplementationRequest request)
        {
            var session = new Domain.Models.SessionModels.CaseStageSession();

            session.SessionDate = request.SessionDate;
            session.JudgementName = request.JudgementName;
            session.SessionTime = request.SessionTime;
            session.DateExchangeMemo = request.DateExchangeMemo;
            session.sessionStatus = SessionStatus.InProgress;
            session.SourceType = request.SourceType;
            stage.CaseStageSessions.Add(session);

        }
        private async Task AddCaseReferralAsync(
         Domain.Models.CaseModels.Case caseModel,
          AddContestImplementationRequest request,
          Guid caseid, Guid CreateBy)
        {
            var referral = new Domain.Models.CaseModels.CaseReferral();
            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(caseid);


            referral.Note = request.Notes;
            referral.TeamMemberType = TeamMemberType.LegalStudy;
            referral.FreomTeammemberType = CurentMemberReferral;
            referral.CreatedBy = CreateBy;
            referral.CreatedOn = DateTime.Now;
            caseModel.CaseReferrals.Add(referral);


        }

        private async Task AddCaseNewsPaperAsync(
     Domain.Models.CaseModels.CaseStage stage,
     AddContestImplementationRequest request,
     CaseTeamMember LegalStudy)
        {

            var newsPaper = new CaseNewsPaper
            {
                TemplateId = request.TemplateId,
                SourceType = request.SourceType,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                CaseStatus = CaseStatus.UnderPreparation,
                CaseId = request.CaseId,
                CaseTeamMemberId = LegalStudy.Id,
            };
            if (request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(newsPaper, request.CaseNewsPaperDepartments, _hosting);

            if (request.File != null)
            {
                var filePath = await Upload.UploadFileSmartAsync(
                    request.File, _hosting, $"CaseNewsPaper/{Guid.NewGuid()}");

                newsPaper.FilePath = filePath;
            }

            stage.CaseNewsPapers ??= new List<CaseNewsPaper>();
            stage.CaseNewsPapers.Add(newsPaper);
        }

        private async Task ApplyReceivingRulingDurationAsync(Case @case, DateTime? ToRegulatoryDuration, CancellationToken cancellationToken)
        {
            var duration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (duration is null) return;

            @case.RegulatoryDurationId = duration.Id;
            @case.FromRegulatoryDuration = DateTime.Now;
            @case.ToRegulatoryDuration = ToRegulatoryDuration ?? DateTime.Now.AddDays((double)duration.NumberOfDays);
        }
    }

}

