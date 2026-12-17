using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.Notification;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.Setting;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.NewsPaper.Command.AcceptPaper
{
    /// <summary>
    /// Handler for processing <see cref="AcceptPaperCommand"/> to accept a newspaper submission.
    /// </summary>
    public class AcceptPaperHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation,
        IHttpContextAccessor _httpContextAccessor,
        INotificationClient _notificationClient,
        IUserClient _userClient,
        IPdfHelper _pdfHelper,
        IWebHostEnvironment _host
    ) : IRequestHandler<AcceptPaperCommand, Result<AcceptPaperResponse>>
    {
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        public async Task<Result<AcceptPaperResponse>> Handle(AcceptPaperCommand request, CancellationToken cancellationToken)
        {
            var paper = await GetPaperAsync(request.Request.NewPaperId, cancellationToken);
            //var validationError = await ValidatePaperAndPermissionsAsync(paper, cancellationToken);
            //if (validationError != null)
            //    return validationError;
            if (paper == null)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["NotFound"]);

            bool isRequestToResume = paper.CaseStage.LKPleadingStage.pleadingType == pleadingType.RequestToResume;
            Domain.Models.CaseModels.CaseStage? deletedCaseStage = null;
            SettingCaseStage? setting = null;

            if (isRequestToResume)
            {
                int RequestToResumeCaseStageIndex = paper.CaseStage.Index ?? 0;

                deletedCaseStage = await GetDeletedCaseStageAsync(paper.CaseId, RequestToResumeCaseStageIndex, cancellationToken);

                if (deletedCaseStage == null)
                    return Result<AcceptPaperResponse>.Error(_sharedLocalizer["CaseStageNotFound"]);

                if (SessionDateConflictHelper.HasConflict(deletedCaseStage.CaseStageSessions, request.Request.SessionDate))
                    return Result<AcceptPaperResponse>.Error(_sharedLocalizer["SessionDateConflict"]);
            }
            else
            {
                setting = await GetStageSettingAsync(paper, cancellationToken);

                if (setting == null)
                    return Result<AcceptPaperResponse>.Error(_sharedLocalizer["NotHaveSetting"]);
            }

            var legalStudy = await GetLegalStudyAsync(paper.CaseStage, cancellationToken);
            if (legalStudy == null)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["LegalStudyNotFound"]);

            // ── Generate the PDF BEFORE any status mutation / SaveChanges ────────
            // Editor-based BOG newspapers (TemplateId != null) generate their PDF when accepted.
            string? generatedPdfPath = null;
            string? previousPdfPath = null;
            if (paper.SourceType == SourceType.BOG &&
                paper.TemplateId != null &&
                !string.IsNullOrWhiteSpace(paper.Description))
            {
                try
                {
                    generatedPdfPath = await _pdfHelper.GenerateAndSaveAsync(
                        paper.Description, PdfHelper.NewsPapersFolder, _host, cancellationToken);
                }
                catch (Exception)
                {
                    return Result<AcceptPaperResponse>.Error(_sharedLocalizer["PdfGenerationFailed"]);
                }

                previousPdfPath = paper.FilePath;
                paper.FilePath = generatedPdfPath;
            }

            Guid caseStageId;
            if (isRequestToResume)
            {
                ReopenDeletedCaseStage(deletedCaseStage!, request.Request);
                caseStageId = deletedCaseStage!.Id;

                CloseCurrentPaperAndStage(paper);

                UpdateCaseStatusForReopenedDeletedStage(paper, deletedCaseStage!);

                //await updatePleadingStageForCase(deletedCaseStage);
            }
            else
            {
                CloseCurrentPaperAndStage(paper);

                var newCaseStage = CreateNewCaseStage(paper, setting!, request.Request);
                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(newCaseStage);
                caseStageId = newCaseStage.Id;

                UpdateCaseStatusFromSetting(paper, setting!);
            }

            legalStudy.CaseMemberProgress = CaseMemberProgress.InProgress;
            await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(legalStudy);

            await ApplyRegulatoryDurationAsync(paper, request.Request.RegulatoryDuration, cancellationToken);
            try
            {
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                if (generatedPdfPath != null)
                    _pdfHelper.DeleteGeneratedFile(generatedPdfPath, _host);
                throw;
            }

            if (generatedPdfPath != null && !string.IsNullOrWhiteSpace(previousPdfPath) && previousPdfPath != generatedPdfPath)
                _pdfHelper.DeleteGeneratedFile(previousPdfPath, _host);


            var oppositeStageType = paper.CaseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;

            var receivers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(a => a.CaseId == paper.CaseId &&
                                         (a.TeamMemberType == TeamMemberType.LegalStudy ||
                                          a.TeamMemberType == TeamMemberType.LegalSupervisor ||
                                          a.TeamMemberType == TeamMemberType.LegalSecretary) &&
                                         a.IsActive &&
                                         a.UserId.HasValue &&
                                         a.UserId.Value != Guid.Empty &&
                                         a.StageTeamMemberType != oppositeStageType)
                .Select(a => a.UserId.Value.ToString())
                .Distinct()
                .ToListAsync(cancellationToken);

            if (!receivers.Any())
            {
                receivers = await _unitOfWork.Repository<CaseTeamMember>()
                    .GetAllAsNoTracking(a => a.CaseId == paper.CaseId &&
                                             (a.TeamMemberType == TeamMemberType.LegalStudy ||
                                              a.TeamMemberType == TeamMemberType.LegalSupervisor ||
                                              a.TeamMemberType == TeamMemberType.LegalSecretary) &&
                                             a.UserId.HasValue &&
                                             a.UserId.Value != Guid.Empty)
                    .Select(a => a.UserId.Value.ToString())
                    .Distinct()
                    .ToListAsync(cancellationToken);
            }

            var partiesText = string.Join("\n", paper.Case.CasePersons
                .Where(x => x.State != State.Deleted)
                .Select(x => $"{x.CasePersonType switch
                {
                    CasePersonType.Plaintiff => "المدعي",
                    CasePersonType.Defendant => "المدعى عليه",
                    CasePersonType.Others => "طرف ثالث",
                    _ => "أخرى"
                }}: {x.Litigant?.Name}"));

            var nextSessionDateTime = request.Request.SessionDate != default
                ? request.Request.SessionDate.Date.Add(request.Request.SessionTime)
                : paper.Case.CaseStages
                    .Where(a => a.State != State.Deleted)
                    .SelectMany(a => a.CaseStageSessions)
                    .OrderByDescending(a => a.SessionDate)
                    .Where(a => a.SessionDate > DateTime.Now && a.sessionStatus != SessionStatus.Finished)
                    .Select(a => a.SessionDate)
                    .FirstOrDefault();

            var nextSessionDateStr = nextSessionDateTime != default
                ? nextSessionDateTime.ToString("dd/MM/yyyy hh:mm tt")
                : string.Empty;

            if (receivers.Any())
            {
                
                var notificationReq = new NotificationsDTO
                {
                    DynamicFields = new List<DynamicFields>
                    {

                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = paper.Case.Code },
                        new DynamicFields { FieldTitle = "المصدر", FieldValue = paper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "تاريخ الجلسة", FieldValue = nextSessionDateStr },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = paper.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                    Receivers = receivers,
                    ActionType = ActionType.ConfirmPleadingAcceptance,
                    CaseId = paper.CaseId
                };

                await _notificationClient.SendDynamicNotifications(notificationReq,_loggedInUserId);
            }

            return Result<AcceptPaperResponse>.Success(new AcceptPaperResponse { CaseStageId = caseStageId }, _sharedLocalizer["UpdatedSuccessfully"]);
        }

        private async Task updatePleadingStageForCase(Domain.Models.CaseModels.CaseStage deletedCaseStage)
        {
            var PleadingStageEntity = await _unitOfWork.Repository<PleadingStage>()
                                                                .GetAllAsTracking(x => x.pleadingType == pleadingType.High && x.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                                                                .FirstOrDefaultAsync();
            if (PleadingStageEntity is null)
                return;

            deletedCaseStage.LKPleadingStageId = PleadingStageEntity.Id;
            deletedCaseStage.LkCaseStatusId = PleadingStageEntity.LKCaseStatusId;
        }

        private async Task<CaseNewsPaper?> GetPaperAsync(Guid paperId, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == paperId && x.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
                .Include(x => x.CaseStage)
                    .ThenInclude(cs => cs.LKPleadingStage)
                .Include(x => x.Case)
                    .ThenInclude(c => c.CasePersons)
                        .ThenInclude(cp => cp.Litigant)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Result<AcceptPaperResponse>?> ValidatePaperAndPermissionsAsync(CaseNewsPaper? paper, CancellationToken cancellationToken)
        {
            if (paper == null)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["NotFound"]);

            if (paper.CaseStage == null)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["CaseStageNotFound"]);

            if (paper.CaseStage.LKPleadingStage == null)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["PleadingStageNotFound"]);

            if (paper.CaseStage.CaseStageStatus == CaseStageStatus.Finished)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["CaseStageAlreadyFinished"]);

            if (paper.CaseStatus != CaseStatus.Deposited)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["CaseStatusNotDeposited"]);

            if (paper.CaseStage.LKPleadingStage.pleadingData != PleadingData.Request)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["NotRequestPleading"]);



            var hasAnotherNewsPaperForSamePleading = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.CaseStageId == paper.CaseStageId &&
                                      x.CaseNewsPaperType == CaseNewsPaperType.NewPaper &&
                                      x.Id != paper.Id)
                .AnyAsync(cancellationToken);

            if (hasAnotherNewsPaperForSamePleading)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["OnlyOneNewsPaperPerPleading"]);

            var teamMemberExpression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive((Guid)paper.CaseId);
            var checkInTeamMember = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(teamMemberExpression)
                .AnyAsync(cancellationToken);

            if (!checkInTeamMember)
                return Result<AcceptPaperResponse>.Error(_sharedLocalizer["DontHavePermission"]);

            return null;
        }

        private async Task<Domain.Models.CaseModels.CaseStage?> GetDeletedCaseStageAsync(Guid? caseId, int RequestToResumeCaseStageIndex, CancellationToken cancellationToken)
        {
            if (RequestToResumeCaseStageIndex == 0)
                RequestToResumeCaseStageIndex = 0;
            else
                RequestToResumeCaseStageIndex = RequestToResumeCaseStageIndex - 1;

            return await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.CaseId == caseId && x.IsDeletion && x.Index == RequestToResumeCaseStageIndex)
                .Include(x => x.Case)
                .Include(x => x.CaseStageSessions)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private void ReopenDeletedCaseStage(Domain.Models.CaseModels.CaseStage deletedCaseStage, AcceptPaperRequest request)
        {
            deletedCaseStage.CaseStageStatus = CaseStageStatus.Inprogress;
            deletedCaseStage.FinishedDate = null;
            deletedCaseStage.IsDeletion = false;
            deletedCaseStage.CaseStageSessions.Add(CreateCaseStageSession(request));
        }

        private static void UpdateCaseStatusForReopenedDeletedStage(CaseNewsPaper paper, Domain.Models.CaseModels.CaseStage deletedCaseStage)
        {
            if (deletedCaseStage.IsExecution)
                paper.Case.ExecutionStatus = ExecutionStatus.AwaitingSession;
            else
                paper.Case.PleadingStatus = PleadingStatus.AwaitingSession;

            paper.Case.CaseStatus = CaseStatus.UnderFollowUp;
        }

        private async Task<SettingCaseStage?> GetStageSettingAsync(CaseNewsPaper paper, CancellationToken cancellationToken)
        {
            return await _unitOfWork.Repository<SettingCaseStage>()
                .GetAllAsNoTracking(x => x.FormCaseStatusId == paper.CaseStage.LkCaseStatusId &&
                                         x.FormPleadingStageId == paper.CaseStage.LKPleadingStageId &&
                                         x.IsNewsPaperSatuts)
                .Include(x => x.ToPleadingStage)
                .Include(x => x.ToCaseStatus)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static void CloseCurrentPaperAndStage(CaseNewsPaper paper)
        {
            paper.IsFinished = true;
            paper.CaseTeamMemberId = null;
            paper.CaseStage.CaseStageStatus = CaseStageStatus.Finished;
            paper.CaseStage.FinishedDate = DateTime.Now;
            paper.IsApproved = true;
            paper.CaseStatus = CaseStatus.Accepted;

        }

        private static Domain.Models.CaseModels.CaseStage CreateNewCaseStage(CaseNewsPaper paper, SettingCaseStage setting, AcceptPaperRequest request)
        {
            var code = request.CaseNumber;
            return new Domain.Models.CaseModels.CaseStage
            {
                CaseNumber = code,
                CaseStageStatus = CaseStageStatus.Inprogress,
                Index = (paper.CaseStage.Index ?? 0) + 1,
                CaseStageType = CaseStageType.Main,
                CaseId = paper.CaseStage.CaseId,
                LkCaseStatusId = setting.ToCaseStatusId,
                LKPleadingStageId = setting.ToPleadingStageId,
                IsExecution = paper.CaseStage.IsExecution,
                IsClaimed = paper.CaseStage.IsClaimed,
                CourtAreaId = request.CourtAreaId,
                ParentCaseStageId = paper.CaseStage.Id,
                CaseStageSessions =
                [
                    CreateCaseStageSession(request)
                ]
            };
        }

        private static void UpdateCaseStatusFromSetting(CaseNewsPaper paper, SettingCaseStage setting)
        {
            if (setting.ToPleadingStage.IsExecution)
                paper.Case.ExecutionStatus = (ExecutionStatus)setting.ToCaseStatus.ExecutionStatus;
            else
                paper.Case.PleadingStatus = setting.ToCaseStatus.PleadingStatus;

            paper.Case.CaseStatus = CaseStatus.UnderFollowUp;
        }

        private async Task ApplyRegulatoryDurationAsync(CaseNewsPaper paper, DateTime toRegulatoryDuration, CancellationToken cancellationToken)
        {
            var regulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes)
                .FirstOrDefaultAsync(cancellationToken);

            paper.Case.RegulatoryDurationId = regulatoryDuration?.Id;
            paper.Case.FromRegulatoryDuration = DateTime.Now;
            paper.Case.ToRegulatoryDuration = toRegulatoryDuration;
        }

        private static global::_4EPlatform.Domain.Models.SessionModels.CaseStageSession CreateCaseStageSession(AcceptPaperRequest request)
        {
            return new global::_4EPlatform.Domain.Models.SessionModels.CaseStageSession
            {
                SessionDate = request.SessionDate,
                SessionTime = request.SessionTime,
                SourceType = request.SourceType,
                JudgementName = request.JudgementName,
                sessionStatus = SessionStatus.InProgress,
                DateExchangeMemo = request.RegulatoryDuration
            };
        }

        private async Task<CaseTeamMember?> GetLegalStudyAsync(Domain.Models.CaseModels.CaseStage caseStage, CancellationToken cancellationToken)
        {
            var oppositeStageType = caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;

            return await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(a => a.TeamMemberType == TeamMemberType.LegalStudy &&
                                      a.IsActive &&
                                      a.teamMemberChangeType == TeamMemberChangeType.Main &&
                                      a.StageTeamMemberType != oppositeStageType &&
                                      a.CaseId == caseStage.CaseId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static void Acceptpaper(CaseNewsPaper paper)
        {
            paper.IsFinished = true;
            paper.CaseTeamMemberId = null;
            paper.IsApproved = true;
            paper.CaseStatus = CaseStatus.Accepted;

        }
    }
}
