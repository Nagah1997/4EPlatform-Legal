using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using LinqKit;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByCertified
{
    public class PassingCaseNewsPaperByCertifiedHandler : IRequestHandler<PassingCaseNewsPaperByCertifiedCommand, Result<PassingCaseNewsPaperByCertifiedResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly Guid _loggedInUserId;
        private readonly IWebHostEnvironment _host;
        private readonly IUserClient _userClient;
        private readonly IPdfHelper _pdfHelper;

        public PassingCaseNewsPaperByCertifiedHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            INotificationClient notificationClient,
            ITeamMemberRefeeral teamMemberReferral, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment host
, IUserClient userClient, IPdfHelper pdfHelper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _teamMemberReferral = teamMemberReferral;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _host = host;
            _userClient = userClient;
            _pdfHelper = pdfHelper;
        }

        /// <summary>
        /// Handles the final approval step by Legal Certified, marking the newspaper as finished and transferring ownership to the Legal Representative.
        /// </summary>
        public async Task<Result<PassingCaseNewsPaperByCertifiedResponse>> Handle(
            PassingCaseNewsPaperByCertifiedCommand request,
            CancellationToken cancellationToken)
        {

            var teamMemberRepo = _unitOfWork.Repository<CaseTeamMember>();

            // ── 1. Load the CaseNewsPaper / Memo ─────────────────────────────────────
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
               .GetAllAsTracking(x => x.Id == request.Request.CaseNewsPaperId)
               .Include(a => a.CaseNewsPaperDepartments)
                    .ThenInclude(a => a.CaseNewsPaperFields)
                    .ThenInclude(a => a.CaseNewsPaperFieldOptins)
               .Include(a => a.Case)
                    .ThenInclude(c => c!.CaseTeamMembers)
               .Include(a => a.Case)
                    .ThenInclude(c => c!.CasePersons)
                        .ThenInclude(p => p.Litigant)
               .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseNewsPaper"]);

            bool Isnewspaper = newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper;

            if (newspaper.SourceType != SourceType.BOG)
                return Result.Error(Isnewspaper
                    ? _sharedLocalizer["NotFoundCaseNewsPaper"]
                    : _sharedLocalizer["NotFoundMemo"]);

            if (newspaper.IsFinished || newspaper.CaseStatus == CaseStatus.Approved || newspaper.CaseStatus == CaseStatus.ApprovedForDeposit)
            {
                return Result.Error(Isnewspaper
                    ? _sharedLocalizer["NewspaperAlreadyApproved"]
                    : _sharedLocalizer["MemoAlreadyApproved"]);
            }

            // ── 2. Authorize: login user must be LegalCertified, active, InProgress, and own this newspaper ──
            var expression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(request.CaseId);
            var isAuthorized = expression.And(x => x.Id == newspaper.CaseTeamMemberId && x.TeamMemberType == TeamMemberType.LegalCertified);

            var currentMember = await teamMemberRepo
                .GetAllAsTracking(isAuthorized)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentMember == null)
                return Result.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);

            // ── 3. Load CaseStage with its newspapers owned by the current member ────
            //       Also include TeamCaseStages to check if member already linked
            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x => x.Id == newspaper.CaseStageId)
                .Include(x => x.CaseNewsPapers.Where(n => n.CaseTeamMemberId == currentMember.Id))
                .Include(x => x.TeamCaseStages.Where(n => n.CaseTeamMemberId == currentMember.Id))
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseStage"]);

            // ── 4. Find the next member: LegalRepresntor ──────
            //var nextMember = await teamMemberRepo
            //    .GetAllAsTracking(x =>
            //        x.CaseId == request.CaseId &&
            //        x.TeamMemberType == TeamMemberType.LegalRepresntor &&
            //        x.IsActive &&
            //        (caseStage.IsExecution
            //            ? (x.StageTeamMemberType == StageTeamMemberType.Execution || x.StageTeamMemberType == StageTeamMemberType.All)
            //            : (x.StageTeamMemberType == StageTeamMemberType.Pleading || x.StageTeamMemberType == StageTeamMemberType.All)))
            //    .FirstOrDefaultAsync(cancellationToken);
            var nextMember = await teamMemberRepo
               .GetAllAsTracking(x => x.Id == request.Request.TeamMemberId)
               .FirstOrDefaultAsync(cancellationToken);
            if (nextMember == null)
                return Result.Error(_sharedLocalizer["NotFoundLegalRepresntor"]); // Needs to be added to localized resources if not exist
            if (nextMember.CaseId != request.CaseId)
                return Result.Error(_sharedLocalizer["ThisMemberNotIncludeThisCase"]);

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.CaseId);

            // ── 4.1 Generate the PDF BEFORE any status mutation / SaveChanges (Memos only) ──
            // Newspapers (CaseNewsPaperType.NewPaper) generate their PDF when accepted in AcceptPaperHandler.
            // Editor-based BOG memos (!Isnewspaper && TemplateId != null) must never be approved without their PDF,
            // so a conversion failure aborts the approval. The description that will be persisted
            // (step 6) is the one rendered here.
            string? generatedPdfPath = null;
            string? previousPdfPath = null;
            var effectiveDescription = !string.IsNullOrWhiteSpace(request.Request.Description)
                ? request.Request.Description
                : newspaper.Description;

            if (!Isnewspaper &&
                newspaper.SourceType == SourceType.BOG &&
                newspaper.TemplateId != null &&
                !string.IsNullOrWhiteSpace(effectiveDescription))
            {
                try
                {
                    generatedPdfPath = await _pdfHelper.GenerateAndSaveAsync(
                        effectiveDescription, PdfHelper.NewsPapersFolder, _host, cancellationToken);
                }
                catch (Exception)
                {
                    return Result.Error(_sharedLocalizer["PdfGenerationFailed"]);
                }

                previousPdfPath = newspaper.FilePath;
                newspaper.FilePath = generatedPdfPath;
            }


            // ── 5. Update newspaper target status and set IsFinished to true & null the ownership ─────────────────────
            newspaper.CaseStatus = Isnewspaper ? CaseStatus.ApprovedForDeposit : CaseStatus.Approved;
            newspaper.IsFinished = true;
            newspaper.CaseTeamMemberId = null;
            newspaper.ApprovalDate = DateTime.Now;

            // ── 6. Update description and save previous version as a comment if changed ──
            if (!string.IsNullOrWhiteSpace(request.Request.Description) &&
                !request.Request.Description.Equals(newspaper.Description, StringComparison.OrdinalIgnoreCase))
            {
                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(new CaseNewsPaperComment
                {
                    CaseNewsPaperId = newspaper.Id,
                    Comment = newspaper.Description ?? string.Empty,
                    CommentType = CommentType.PreviosVersion,
                });

                newspaper.Description = request.Request.Description;
            }

            // ── 7. Update Case.CaseStatus if case is under approval ──
            //await _unitOfWork.Repository<Case>().ExecuteUpdateAsync(
            //      x => x.Id == request.CaseId&& x.CaseStatus == CaseStatus.UnderApproval,
            //      s => s.SetProperty(b => b.CaseStatus, (CaseStatus)request.Request.TargetStatus),
            //      cancellationToken);
            var caseEntity = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.CaseId && x.CaseStatus == CaseStatus.UnderApproval)
                .FirstOrDefaultAsync(cancellationToken);
            if (caseEntity != null)
                caseEntity.CaseStatus = Isnewspaper ? CaseStatus.ApprovedForDeposit : CaseStatus.Approved;
            // ── 8. Update member progress ─────────────────────────────────────────────
            //       Only mark current member as Finished if they have no remaining newspapers on this stage
            var currentMemberHasMoreNewspapers = caseStage.CaseNewsPapers
                .Any(x => x.CaseTeamMemberId == currentMember.Id && x.Id != newspaper.Id);

            if (!currentMemberHasMoreNewspapers)
                currentMember.CaseMemberProgress = CaseMemberProgress.Finished;

            nextMember.CaseMemberProgress = CaseMemberProgress.InProgress;


            // ── 9. Link current member to CaseStage via TeamCaseStage if not already linked ──
            var alreadyLinked = caseStage.TeamCaseStages
                .Any(x => x.CaseTeamMemberId == currentMember.Id);

            if (!alreadyLinked)
            {
                await _unitOfWork.Repository<TeamCaseStage>().AddAsync(new TeamCaseStage
                {
                    CaseStageId = caseStage.Id,
                    CaseTeamMemberId = currentMember.Id
                });
            }

            // ── 10. Optionally add a CaseReferral note ────────────────────────────────
            if (!string.IsNullOrWhiteSpace(request.Request.Note) && nextMember != null)
            {
                await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                {
                    CaseId = request.CaseId,
                    Note = request.Request.Note,
                    MemberAction = MemberAction.Passing,
                    UserId = nextMember.UserId.GetValueOrDefault(),
                    TeamMemberType = nextMember.TeamMemberType,
                    FreomTeammemberType = CurentMemberReferral,
                    CaseNewsPaperID = newspaper.Id,
                    CreatedBy = _loggedInUserId,
                    CreatedOn = DateTime.Now,
                });
            }

            // ── 11. Record History entry ──────────────────────────────────────────────
            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseNewsPaperId = newspaper.Id,
                Note = request.Request.Note,
                Action = HistoryAction.Certified, // Choosing a reasonable log action for this state
                ToTeamMemberId = nextMember?.Id,
                FromMemberType = currentMember.TeamMemberType,
                CreatedOn = DateTime.Now
            });

            // ── 12. Persist all changes ───────────────────────────────────────────────
            try
            {
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();
            }
            catch
            {
                // Do not leave an orphaned PDF behind when the approval could not be persisted.
                if (generatedPdfPath != null)
                    _pdfHelper.DeleteGeneratedFile(generatedPdfPath, _host);
                throw;
            }

            // The newspaper now points at the freshly generated PDF: remove a stale previous one.
            if (generatedPdfPath != null && !string.IsNullOrWhiteSpace(previousPdfPath) && previousPdfPath != generatedPdfPath)
                _pdfHelper.DeleteGeneratedFile(previousPdfPath, _host);


            var result = Result<PassingCaseNewsPaperByCertifiedResponse>.Success(
                new PassingCaseNewsPaperByCertifiedResponse { },
                Isnewspaper ? _sharedLocalizer["PassingCaseNewsPaperSuccess"] : _sharedLocalizer["PassingMemoSuccess"]);

            var receivers = newspaper.Case?.CaseTeamMembers?.Select(a => a.UserId.ToString()).ToList() ?? new List<string>();

            if (receivers.Any())
            {

                var LoginUser = await _userClient.GetUsersByIds(new List<string> { _loggedInUserId.ToString() });
                var fullName = LoginUser?.Select(a => $"{a.FirstName} {a.SecondName} {a.ThirdName}").FirstOrDefault();

                var partiesText = newspaper.Case?.CasePersons != null
                    ? string.Join("\n", newspaper.Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                    { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"))
                    : string.Empty;

                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = newspaper.Case?.Code ?? string.Empty },
                        new DynamicFields { FieldTitle = "نوع الصحيفة أو المذكرة", FieldValue = newspaper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "اسم المعتمد", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = newspaper.Case?.SummaryOfTheLawsuit ?? string.Empty },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                    Receivers = receivers,
                    ActionType = ActionType.ApprovePleading,
                    CaseId = newspaper.CaseId

                };
                await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUserId);
            }
            return result;
        }
    }
}
