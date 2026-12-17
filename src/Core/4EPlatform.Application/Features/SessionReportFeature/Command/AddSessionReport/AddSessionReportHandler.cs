using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult;
using _4EPlatform.Application.Features.SessionReportFeature.Command.Validation;
using _4EPlatform.Domain.Models.SessionModels;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport
{
    /// <summary>
    /// Orchestrates the AddSessionReport flow:
    /// 1. Validates the request.
    /// 2. Creates the SessionReport entity.
    /// 3. Closes the current CaseStageSession.
    /// 4. Delegates business logic to the matching IHandleSessionResult strategy.
    /// 5. Persists attachments, saves, and commits.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="AddSessionReportCommand"/> to create a session report for a case stage session.
    /// </summary>
    public class AddSessionReportHandler : IRequestHandler<AddSessionReportCommand, Result<AddSessionReportResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;
        public ResponsePagination _ResponsePagination;
        private readonly INotificationClient _notificationClient;
        private readonly IUserClient _userClient;

        public AddSessionReportHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment hosting,
            INotificationClient notificationClient
,
            IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _hosting = hosting;
            _notificationClient = notificationClient;
            _ResponsePagination = new ResponsePagination();
            _notificationClient = notificationClient;
            _userClient = userClient;
        }

        public async Task<Result<AddSessionReportResponse>> Handle(
            AddSessionReportCommand command,
            CancellationToken cancellationToken)
        {
            // ── 1. Validate ───────────────────────────────────────────────────────

            var validator = new AddSessionReportValidator(_unitOfWork, _sharedLocalizer);
            var validationResult = await validator.ValidateAsync(command);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<AddSessionReportResponse>.Error(new ErrorList(errors));
            }


            // check loginuser is LegalRepresntor 


            var LegalRepresntor = await _unitOfWork.Repository<CaseTeamMember>().GetAllAsNoTracking(a => a.UserId == _loggedInUser &&
                                                                       a.TeamMemberType == TeamMemberType.LegalRepresntor &&
                                                                       a.CaseMemberProgress == CaseMemberProgress.InProgress).FirstOrDefaultAsync();

            if (LegalRepresntor == null)
                return Result<AddSessionReportResponse>.Error(_sharedLocalizer["LegalRepresntorOnlyCanTakeAction"]);

            // ── 2. Load session with full navigation graph ────────────────────────
            var session = await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
            .GetAllAsTracking(s => s.Id == command.Request.CaseStageSessionId)
            .Include(s => s.CaseStage)
                .ThenInclude(cs => cs.Case)
                 .ThenInclude(a => a.CaseTeamMembers)
            .Include(s => s.CaseStage)
                .ThenInclude(cs => cs.CaseStageSessions)
            .FirstOrDefaultAsync(cancellationToken);

            if (session is null)
                return Result<AddSessionReportResponse>.Error(_sharedLocalizer["NotFound"]);

            if (session.SessionDate > DateTime.Now)
                return Result<AddSessionReportResponse>.Error(_sharedLocalizer["TheSessionDateMustEnd"]);


            //── 3.Execute inside a transaction ───────────────────────────────────


            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var sessionReport = await CreateSessionReportAsync(command);

                session.sessionStatus = SessionStatus.Finished;

                var strategyResult = await ResolveStrategy(command.Request.SessionResult)
                    .HandleAsync(command.Request, session.CaseStage, session.CaseStage.Case, session, true, sessionReport.Id, cancellationToken);

                if (strategyResult.IsError())
                {
                    await _unitOfWork.RollbackAsync();
                    return Result<AddSessionReportResponse>.Error(new ErrorList(strategyResult.Errors));
                }

                if (command.Request.Attachment is { Count: > 0 })
                    await AddAttachmentsAsync(command, sessionReport);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                if (session.CaseStage.Case.CaseStatus == CaseStatus.AwaitingJudgmentCopy)
                {
                    await SendDynamicNotifications(session.CaseStage.Case, session.CaseStage);
                }
                var currentCase = session.CaseStage.Case;
                var receivers = currentCase.CaseTeamMembers.Select(a => new { a.UserId, a.TeamMemberType }).Where(a => a.TeamMemberType == TeamMemberType.LegalStudy || a.TeamMemberType == TeamMemberType.LegalSecretary || a.TeamMemberType == TeamMemberType.LegalSupervisor).ToList();

                var partiesText = string.Join("\n", currentCase.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));

                var LoginUser = await _userClient.GetUsersByIds(new List<string> { _loggedInUser.ToString() });
                var fullName = LoginUser?.Select(a => a.FirstName + a.SecondName + a.ThirdName).FirstOrDefault();


                var NotificationReq = new NotificationsDTO()
                {

                    DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = currentCase.Code },
                        new DynamicFields { FieldTitle = "رقم الجلسة", FieldValue = command.Request.CaseStageSessionId.ToString() ?? "لا يوجد" },
                        new DynamicFields { FieldTitle = "اسم الممثل ", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "نص تقرير الجلسة", FieldValue =session.SessionReport.OrderByDescending(a=>a.CreatedOn).Select(a=>a.JudgmentComment).FirstOrDefault() ?? "لا يوجد" },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText ?? "لا يوجد" },

                        new DynamicFields{FieldTitle = "ملخص موضوع الدعوي",FieldValue = currentCase.SummaryOfTheLawsuit  ?? "لا يوجد"},
                //        new DynamicFields { FieldTitle = "محتوى الحكم", FieldValue =session.SessionReport.OrderByDescending(a=>a.CreatedOn).Select(a=>a.JudgmentComment).FirstOrDefault()?? "لا يوجد" },
                 //       new DynamicFields { FieldTitle = "التعليقات", FieldValue =session.SessionReport.OrderByDescending(a=>a.CreatedOn).Select(a=>a.JudgmentComment).FirstOrDefault()?? "لا يوجد" },
                   //     new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText?? "لا يوجد" },
                        new DynamicFields { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy") ?? "لا يوجد"},
                        new DynamicFields { FieldTitle = "وقت الحدث", FieldValue = DateTime.Now.ToString("hh:mm tt")?? "لا يوجد" },
                    },
                    Receivers = receivers?.Select(a => a.UserId.ToString()).ToList(),
                    ActionType = ActionType.AddSessionReport,
                    CaseId = currentCase.Id

                };
                await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
                return Result<AddSessionReportResponse>.Success(
                    new AddSessionReportResponse
                    {
                        SessionReportDto = new SessionReportResponseDto { Id = sessionReport.Id }
                    },
                    _sharedLocalizer["CreatedSuccessfully"]);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        private async Task SendDynamicNotifications(Case caseModel, Domain.Models.CaseModels.CaseStage? caseStage)
        {
            var oppositeStageType = caseStage != null ? caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution : StageTeamMemberType.Execution;

            var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));

            var receiversList = caseModel.CaseTeamMembers
                .Where(x => (x.TeamMemberType == TeamMemberType.LegalRepresntor || x.TeamMemberType == TeamMemberType.LegalSupervisor || x.TeamMemberType == TeamMemberType.LegalSecretary)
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
                    FieldTitle = "تاريخ الحدث",
                    FieldValue = DateTime.Now.ToString("dd/MM/yyyy")
                },
                new DynamicFields()
                {
                    FieldTitle = "وقت الحدث",
                    FieldValue = DateTime.Now.ToString("hh:mm tt")
                },
                 new DynamicFields()
                {
                    FieldTitle = "مختصر منطوق الحكم",
                    FieldValue = caseModel.Judgment ??"",
                }
            };

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = receiversList,
                ActionType = ActionType.JudgmentCopyDeadlineReached,
                CaseId = caseModel.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);
        }

        // ══════════════════════════════════════════════════════════════════════════
        // Strategy resolver
        // ══════════════════════════════════════════════════════════════════════════

        private IHandleSessionResult ResolveStrategy(SessionResult sessionResult) =>
            sessionResult switch
            {
                SessionResult.Delay => new HandleDelay(_unitOfWork),
                SessionResult.Deletion => new HandleDeletion(_unitOfWork),
                SessionResult.Judgment => new HandleJudgment(_unitOfWork),
                _ => throw new ArgumentOutOfRangeException(nameof(sessionResult), sessionResult, null)
            };

        // ══════════════════════════════════════════════════════════════════════════
        // Private helpers
        // ══════════════════════════════════════════════════════════════════════════

        private async Task<SessionReport> CreateSessionReportAsync(AddSessionReportCommand command)
        {
            var req = command.Request;

            var sessionReport = new SessionReport
            {
                CaseStageSessionId = req.CaseStageSessionId,
                IsAttended = req.IsAttended,
                SessionResult = req.SessionResult,
                Notes = req.Notes,
                // Reason is stored here only — not on CaseStageSession
                Reason = req.deletionRequest?.Reason ?? req.delayRequest?.Reason,
                // Judgment-specific fields
                CaseResult = req.judgmentRequest?.CaseResult,
                JudmentStatus = req.judgmentRequest?.JudmentStatus,
                SummeryJudgmenType = req.judgmentRequest?.SummeryJudgmenType,
                JudgmentComment = req.judgmentRequest?.JudgmentComment,
                // Deletion-specific field
                ReturnCaseDuration = req.deletionRequest?.ReturnCaseDuration,
            };

            await _unitOfWork.Repository<SessionReport>().AddAsync(sessionReport);
            await _unitOfWork.SaveChangesAsync();
            return sessionReport;
        }

        private async Task AddAttachmentsAsync(AddSessionReportCommand command, SessionReport sessionReport)
        {
            foreach (var dto in command.Request.Attachment ?? new())
            {
                var fileUrl = dto.AttachmentFile is not null
                    ? await Upload.UploadFileSmartAsync(
                          dto.AttachmentFile,
                          _hosting,
                          $"SessionReport/{Guid.NewGuid()}SessionReportAttachments")
                    : await Upload.UploadBase64FileAsync(dto.FileUrl, dto.FileName, _hosting, "SessionReport");

                sessionReport.SessionReportAttachments.Add(new SessionReportAttachment
                {
                    FileName = Upload.GetFileName(dto.FileName),
                    Name = dto.Name,
                    FileUrl = fileUrl,
                    Description = dto.Description,
                    Note = dto.Note,
                    LkAttachmentTypeId = dto.LkAttachmentTypeId,
                    LkSecretLevelId = dto.LkSecretLevelId,
                });
            }
        }
    }
}
