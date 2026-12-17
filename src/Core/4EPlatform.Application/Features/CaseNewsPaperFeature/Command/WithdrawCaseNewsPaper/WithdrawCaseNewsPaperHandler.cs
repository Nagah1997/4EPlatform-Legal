using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;


namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.WithdrawCaseNewsPaper
{
    public class WithdrawCaseNewsPaperHandler : IRequestHandler<WithdrawCaseNewsPaperCommand, Result<WithdrawCaseNewsPaperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly Guid loggedInUserId;
        private readonly INotificationClient _notificationClient;
        private readonly IUserClient _userClient;
        private readonly IPdfHelper _pdfHelper;
        private readonly IWebHostEnvironment _host;

        public WithdrawCaseNewsPaperHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            IHttpContextAccessor httpContextAccessor,
            INotificationClient notificationClient,
            IUserClient userClient,
            IPdfHelper pdfHelper,
            IWebHostEnvironment host)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _userClient = userClient;
            _pdfHelper = pdfHelper;
            _host = host;
        }

        /// <summary>
        /// Allows a user who previously passed a newspaper to retract it back into their possession if the current holder has not moved it yet.
        /// </summary>
        public async Task<Result<WithdrawCaseNewsPaperResponse>> Handle(
            WithdrawCaseNewsPaperCommand request,
            CancellationToken cancellationToken)
        {
            var teamMemberRepo = _unitOfWork.Repository<CaseTeamMember>();

            // ── 1. Load the CaseNewsPaper ────────────────────────────────────────────
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseNewsPaperId &&
                                  x.SourceType == SourceType.BOG
                                  /*&& !x.IsFinished && x.CaseStatus != CaseStatus.Approved && x.CaseStatus != CaseStatus.ApprovedForDeposit &&x.CaseTeamMemberId!=null*/)
                .Include(x => x.Case)
                .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseNewsPaper"]);


            if (newspaper.CaseTeamMemberId == null && newspaper.IsFinished)
            {
                if (newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper && newspaper.CaseStatus != CaseStatus.ApprovedForDeposit)
                    return Result.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);

                if (newspaper.CaseNewsPaperType != CaseNewsPaperType.NewPaper && newspaper.CaseStatus != CaseStatus.Approved)
                    return Result.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);
            }

            // ── 2. Authorize: Check if the logged-in user is an active team member ─────
            var expression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.CaseId);
            var currentUserMember = await teamMemberRepo
                .GetAllAsTracking(expression)
                .OrderByDescending(x => x.Index)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentUserMember == null)
                return Result.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);

            var currentHolderMember = await teamMemberRepo.GetAllAsTracking(x => (newspaper.CaseTeamMemberId != null &&
                                                                                      x.Id == newspaper.CaseTeamMemberId)
                                                                                      || (x.TeamMemberType == TeamMemberType.LegalRepresntor && newspaper.IsFinished))
                                                           .FirstOrDefaultAsync(cancellationToken);

            if (currentHolderMember == null)
                return Result.Error(_sharedLocalizer["UserNotFound"]);

            if (currentHolderMember.UserId == loggedInUserId)
                return Result.Error(_sharedLocalizer["YouAlreadyHaveThisNewspaper"]);

            // ── 3. Validate Withdraw Condition ───────────────────────────────────────
            // Get Last History Record For This Newspaper
            var lastHistory = await _unitOfWork.Repository<History>()
                .GetAllAsNoTracking(h => h.CaseNewsPaperId == newspaper.Id && h.Action != HistoryAction.Delete)
                .OrderByDescending(h => h.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);

            if (lastHistory == null)
                return Result.Error(_sharedLocalizer["NoHistoryFoundToWithdraw"]);

            // The logged in user must be the one who passed it (CreatedBy)
            // And it must still be assigned to the one they passed it to (ToTeamMemberId)
            if (lastHistory.CreatedBy != loggedInUserId)
            {
                var userHasPassed = await _unitOfWork.Repository<History>()
                    .GetAllAsNoTracking(h => h.CaseNewsPaperId == newspaper.Id &&
                                             (h.Action == HistoryAction.Passing || h.Action == HistoryAction.Certified) &&
                                             h.CreatedBy == loggedInUserId)
                    .AnyAsync(cancellationToken);

                if (userHasPassed)
                    return Result.Error(_sharedLocalizer["CannotWithdrawBecauseItHasMoved"]);

                return Result.Error(_sharedLocalizer["YouDidNotPassThisNewspaperToWithdrawIt"]);
            }

            if (newspaper.CaseTeamMemberId != lastHistory.ToTeamMemberId && newspaper.IsFinished == false)
                return Result.Error(_sharedLocalizer["CannotWithdrawBecauseItHasMoved"]);

            // ── 6. Update Owner and Status ───────────────────────────────────────────
            newspaper.CaseTeamMemberId = currentUserMember.Id;

            var targetStatus = newspaper.Case.CaseStatus;

            switch (currentUserMember.TeamMemberType)
            {
                case TeamMemberType.LegalStudy:
                    targetStatus = CaseStatus.UnderStudy;
                    break;
                case TeamMemberType.Legalparticipant:
                    targetStatus = CaseStatus.UnderReview;
                    break;
                case TeamMemberType.LegalCertified:
                    targetStatus = CaseStatus.UnderApproval;
                    newspaper.IsFinished = false;
                    newspaper.ApprovalDate = null;
                    break;
                default:
                    break;
            }
            // Assuming withdrawing returns it to under review state, matching returned behavior
            // The document is no longer approved: drop its generated PDF (it is regenerated on the next approval).
            // Only editor-based documents (TemplateId != null) own a generated file; uploaded files are never touched.
            string? stalePdfPath = null;
            if (newspaper.TemplateId != null && PdfHelper.IsGeneratedPath(newspaper.FilePath))
            {
                stalePdfPath = newspaper.FilePath;
                newspaper.FilePath = null;
            }

            newspaper.CaseStatus = targetStatus;
            if (newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
            {
                newspaper.Case.CaseStatus = targetStatus;
            }

            // ── 7. Update member progress ─────────────────────────────────────────────
            currentUserMember.CaseMemberProgress = CaseMemberProgress.InProgress;

            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == newspaper.CaseStageId)
                .Include(x => x.CaseNewsPapers)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage != null)
            {
                var holderHasMoreNewspapers = caseStage.CaseNewsPapers
                    .Any(x => x.CaseTeamMemberId == currentHolderMember.Id && x.Id != newspaper.Id);

                if (!holderHasMoreNewspapers)
                    currentHolderMember.CaseMemberProgress = CaseMemberProgress.Finished;
            }

            // ── 8. Record History entry ──────────────────────────────────────────────
            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseNewsPaperId = newspaper.Id,
                Note = request.Request.Note,
                Action = HistoryAction.Withdraw,
                ToTeamMemberId = currentUserMember.Id,
                FromMemberType = currentHolderMember.TeamMemberType,
            });

            // ── 9. Persist all changes ───────────────────────────────────────────────
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // Delete the stale PDF only after the change is safely persisted.
            if (stalePdfPath != null)
                _pdfHelper.DeleteGeneratedFile(stalePdfPath, _host);





            var result = Result<WithdrawCaseNewsPaperResponse>.Success(
                new WithdrawCaseNewsPaperResponse { },
                _sharedLocalizer["CaseNewsPaperWithdrawSuccess"]);

            var tonotificationUser = currentHolderMember.UserId?.ToString();
            var receivers = !string.IsNullOrWhiteSpace(tonotificationUser)
                ? new List<string> { tonotificationUser.ToLower() }
                : new List<string>();
            if (receivers.Any())
            {
                var LoginUser = await _userClient.GetUsersByIds(new List<string> { loggedInUserId.ToString() });
                var fullName = LoginUser?.Select(a => $"{a.FirstName} {a.SecondName} {a.ThirdName}").FirstOrDefault();

                var partiesText = string.Join("\n", newspaper.Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));


                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = newspaper.Case.Code },
                        new DynamicFields { FieldTitle = "نوع الصحيفة أو المذكرة", FieldValue = newspaper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "اسم الساحب", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = newspaper.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                    Receivers = receivers,
                    ActionType = ActionType.WithdrawPleading,
                    CaseId = newspaper.CaseId

                };
                await _notificationClient.SendDynamicNotifications(NotificationReq, loggedInUserId);
            }
            return result;
        }
    }
}
