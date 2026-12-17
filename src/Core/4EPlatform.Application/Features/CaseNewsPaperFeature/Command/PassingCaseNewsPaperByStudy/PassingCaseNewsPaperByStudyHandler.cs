using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using LinqKit;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByStudy
{
    public class PassingCaseNewsPaperByStudyHandler : IRequestHandler<PassingCaseNewsPaperByStudyCommand, Result<PassingCaseNewsPaperByStudyResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly Guid _loggedInUserId;
        private readonly IWebHostEnvironment _host;
        private readonly IUserClient _userClient;

        public PassingCaseNewsPaperByStudyHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            INotificationClient notificationClient,
            ITeamMemberRefeeral teamMemberReferral, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment host, IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _teamMemberReferral = teamMemberReferral;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _host = host;
            _userClient = userClient;
        }
        /// <summary>
        /// Handles the transition of a case newspaper from a Legal Study team member to a Legal Participant, updating ownership, status, and progress.
        /// </summary>
        public async Task<Result<PassingCaseNewsPaperByStudyResponse>> Handle(
            PassingCaseNewsPaperByStudyCommand request,
            CancellationToken cancellationToken)
        {
            var teamMemberRepo = _unitOfWork.Repository<CaseTeamMember>();

            // ── 1. Load the CaseNewsPaper ────────────────────────────────────────────
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseNewsPaperId &&
                                  x.SourceType == SourceType.BOG && x.CaseStatus != CaseStatus.Approved && x.CaseStatus != CaseStatus.ApprovedForDeposit)
                .Include(a => a.CaseNewsPaperDepartments)
                .ThenInclude(a => a.CaseNewsPaperFields)
                .ThenInclude(a => a.CaseNewsPaperFieldOptins)
                .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseNewsPaper"]);

            // ── 2. Authorize: login user must be LegalStudy, active, InProgress, and own this newspaper ──
            var expression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(request.CaseId);
            var isAuthorized = expression.And(x => x.Id == newspaper.CaseTeamMemberId && x.TeamMemberType == TeamMemberType.LegalStudy);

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
                .Include(x => x.CaseStageSessions.Where(s => s.sessionStatus == SessionStatus.InProgress && s.DateExchangeMemo >= DateTime.Now))
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseStage"]);

            // ── 4. Find the next member: first active LegalParticipant by Index ──────
            //       Filter by StageTeamMemberType based on whether the stage is execution or pleading
            //var nextMember = await teamMemberRepo
            //    .GetAllAsTracking(x =>
            //        x.CaseId == request.CaseId &&
            //        x.TeamMemberType == TeamMemberType.Legalparticipant &&
            //        x.IsActive &&
            //        (caseStage.IsExecution
            //            ? (x.StageTeamMemberType == StageTeamMemberType.Execution || x.StageTeamMemberType == StageTeamMemberType.All)
            //            : (x.StageTeamMemberType == StageTeamMemberType.Pleading || x.StageTeamMemberType == StageTeamMemberType.All)))
            //    .OrderBy(x => x.Index)
            //    .FirstOrDefaultAsync(cancellationToken);
            var nextMember = await teamMemberRepo
                .GetAllAsTracking(x => x.Id == request.Request.TeamMemberId)
                .FirstOrDefaultAsync(cancellationToken);
            if (nextMember == null)
                return Result.Error(_sharedLocalizer["NotFoundLegalParticipant"]);
            if (nextMember.CaseId != request.CaseId)
                return Result.Error(_sharedLocalizer["ThisMemberNotIncludeThisCase"]);

            bool isValid = nextMember.TeamMemberType == TeamMemberType.Legalparticipant ||
               nextMember.TeamMemberType == TeamMemberType.LegalCertified;

            if (!isValid)
            {
                return Result.Error(_sharedLocalizer["ThisMemberNotLegalParticipantOrLegalCertified"]);
            }

            // ── 5. Update newspaper status and transfer ownership ─────────────────────
            var targetStatus = nextMember.TeamMemberType == TeamMemberType.Legalparticipant ? CaseStatus.UnderReview : CaseStatus.UnderApproval;
            newspaper.CaseStatus = targetStatus;
            newspaper.CaseTeamMemberId = nextMember.Id;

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

            #region
            // ── 7. Update Case.CaseStatus only if no other newspapers exist on this stage ──
            //var hasOtherNewspapersOnStage = await _unitOfWork.Repository<CaseNewsPaper>()
            //    .GetAllAsNoTracking(x => x.CaseStageId == newspaper.CaseStageId && x.Id != newspaper.Id)
            //    .AnyAsync(cancellationToken);

            //if (!hasOtherNewspapersOnStage)
            //{
            //    var caseEntity = await _unitOfWork.Repository<Case>()
            //       .GetAllAsTracking(x => x.Id == request.CaseId)
            //       .FirstOrDefaultAsync(cancellationToken);

            //    if (caseEntity != null)
            //        caseEntity.CaseStatus = targetStatus;

            //    //await _unitOfWork.Repository<Case>().ExecuteUpdateAsync(
            //    //    x => x.Id == request.CaseId,
            //    //    s => s.SetProperty(b => b.CaseStatus, targetStatus),
            //    //    cancellationToken);
            //}
            #endregion

            if (newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
            {
                var caseEntity = await _unitOfWork.Repository<Case>()
                                   .GetAllAsTracking(x => x.Id == request.CaseId)
                                   .FirstOrDefaultAsync(cancellationToken);

                if (caseEntity != null)
                    caseEntity.CaseStatus = targetStatus;
            }
            // ── 8. Update member progress ─────────────────────────────────────────────
            //       Only mark current member as Finished if they have no remaining newspapers on this stage

            var currentMemberHasMoreNewspapers = caseStage.CaseNewsPapers
                .Any(x => x.CaseTeamMemberId == currentMember.Id && x.Id != newspaper.Id);

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.CaseId);


            if (!currentMemberHasMoreNewspapers && !caseStage.CaseStageSessions.Any())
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
            if (!string.IsNullOrWhiteSpace(request.Request.Note))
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
                Action = HistoryAction.Passing,
                ToTeamMemberId = nextMember.Id,
                FromMemberType = currentMember.TeamMemberType,
                CreatedOn = DateTime.Now,

            });
            // CaseNewsPaperDepartment
            if (request.Request.UpdateCaseNewsPaperDepartmentRequestDtos != null && request.Request.UpdateCaseNewsPaperDepartmentRequestDtos.Any())
            {

                await UpdateCaseNewsPaperDepartment.UpdateDepartment(newspaper, _host, request.Request.UpdateCaseNewsPaperDepartmentRequestDtos.ToArray());
            }
            // ── 12. Persist all changes ───────────────────────────────────────────────
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var result = Result<PassingCaseNewsPaperByStudyResponse>.Success(
                new PassingCaseNewsPaperByStudyResponse { },
                _sharedLocalizer["PassingCaseNewsPaperSuccess"]);

            var receivers = new List<string> { nextMember.UserId.GetValueOrDefault().ToString().ToLower() };


            if (receivers.Any())
            {
                var LoginUser = await _userClient.GetUsersByIds(new List<string> { _loggedInUserId.ToString() });
                var fullName = LoginUser?.Select(a => $"{a.FirstName} {a.SecondName} {a.ThirdName}").FirstOrDefault();

                var partiesText = string.Join("\n", newspaper.Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));


                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = newspaper.Case.Code },
                        new DynamicFields { FieldTitle = "نوع الصحيفة أو المذكرة", FieldValue = newspaper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "اسم الممرر", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = newspaper.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                    Receivers = receivers,
                    ActionType = ActionType.TransferPleading,
                    CaseId = newspaper.CaseId

                };
                await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUserId);
            }


            return result;
        }
    }
}
