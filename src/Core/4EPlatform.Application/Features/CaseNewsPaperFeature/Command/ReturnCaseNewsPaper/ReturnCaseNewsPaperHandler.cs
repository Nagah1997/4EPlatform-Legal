using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.ReturnCaseNewsPaper
{
    public class ReturnCaseNewsPaperHandler : IRequestHandler<ReturnCaseNewsPaperCommand, Result<ReturnCaseNewsPaperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly Guid _loggedInUserId;
        private readonly IUserClient _userClient;
        private readonly IPdfHelper _pdfHelper;
        private readonly IWebHostEnvironment _host;

        public ReturnCaseNewsPaperHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ILoginUserValidation loginUserValidation,
            INotificationClient notificationClient,
            ITeamMemberRefeeral teamMemberReferral, IHttpContextAccessor httpContextAccessor, IUserClient userClient,
            IPdfHelper pdfHelper, IWebHostEnvironment host)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _teamMemberReferral = teamMemberReferral;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _userClient = userClient;
            _pdfHelper = pdfHelper;
            _host = host;
        }

        /// <summary>
        /// Handles returning a case newspaper to a designated team member and sets the status to Returned.
        /// </summary>
        public async Task<Result<ReturnCaseNewsPaperResponse>> Handle(
    ReturnCaseNewsPaperCommand request,
    CancellationToken cancellationToken)
        {
            var teamMemberRepo = _unitOfWork.Repository<CaseTeamMember>();

            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseNewsPaperId &&
                                       x.SourceType == SourceType.BOG)
                .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result.Error(_sharedLocalizer["NotFoundCaseNewsPaper"]);

            var expression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(request.CaseId);

            var currentMember = await teamMemberRepo
                .GetAllAsTracking(expression)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentMember == null)
                return Result.Error(_sharedLocalizer["YouAreNotAuthorizedToPerformThisAction"]);

            if (currentMember.TeamMemberType != TeamMemberType.LegalRepresntor)
            {
                if (newspaper.CaseStatus == CaseStatus.Approved && newspaper.CaseStatus == CaseStatus.ApprovedForDeposit)
                {
                    return Result.Error(_sharedLocalizer["OnlyLegalRepresentativeCanReturnApprovedNewspaper"]);
                }
            }

            var nextMember = await teamMemberRepo.GetAllAsTracking(x => x.CaseId == request.CaseId && x.Id == request.Request.TeamMemberId && x.IsActive).FirstOrDefaultAsync(cancellationToken);

            if (nextMember == null)
                return Result.Error(_sharedLocalizer["UserNotFound"]);

            newspaper.CaseTeamMemberId = nextMember.Id;
            newspaper.CaseStatus = CaseStatus.Returned;
            newspaper.IsFinished = false;

            string? previousPdfPath = null;
            if (newspaper.TemplateId != null && PdfHelper.IsGeneratedPath(newspaper.FilePath))
            {
                previousPdfPath = newspaper.FilePath;
                newspaper.FilePath = null;
            }

            var caseEntity = await _unitOfWork.Repository<Case>().GetAllAsTracking(x => x.Id == request.CaseId).Include(c => c.CasePersons.Where(p => p.State != State.Deleted)).ThenInclude(p => p.Litigant).FirstOrDefaultAsync(cancellationToken);

            if (caseEntity != null)
            {
                if (newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
                    caseEntity.CaseStatus = CaseStatus.Returned;
                else if (newspaper.CaseNewsPaperType == CaseNewsPaperType.FinalReport)
                    caseEntity.CaseStatus = CaseStatus.AwaitingFinalReport;
            }

            if (!string.IsNullOrWhiteSpace(request.Request.Description) &&
                !request.Request.Description.Equals(newspaper.Description, StringComparison.OrdinalIgnoreCase))
            {
                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(new CaseNewsPaperComment
                {
                    CaseNewsPaperId = newspaper.Id,
                    Comment = newspaper.Description ?? "",
                    CommentType = CommentType.PreviosVersion,
                    CommentPreviosType = CommentPreviosType.Returned,
                });

                newspaper.Description = request.Request.Description;
            }

            // ── 3. Stage check ──
            if (newspaper.CaseNewsPaperType != CaseNewsPaperType.FinalReport)
            {
                var stageInfo = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                    .GetAllAsNoTracking(x => x.Id == newspaper.CaseStageId)
                    .Select(s => new
                    {
                        HasMoreNewspapers = s.CaseNewsPapers.Any(n =>
                            n.CaseTeamMemberId == currentMember.Id && n.Id != newspaper.Id)
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (stageInfo == null)
                    return Result.Error(_sharedLocalizer["NotFoundCaseStage"]);

                if (!stageInfo.HasMoreNewspapers)
                    currentMember.CaseMemberProgress = CaseMemberProgress.Finished;
            }
            else
            {
                currentMember.CaseMemberProgress = CaseMemberProgress.Finished;
            }

            nextMember.CaseMemberProgress = CaseMemberProgress.InProgress;

            var loginUserTask = _userClient.GetUsersByIds(new List<string> { _loggedInUserId.ToString() });

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.CaseId);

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

            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseNewsPaperId = newspaper.Id,
                Note = request.Request.Note,
                Action = HistoryAction.Returned,
                ToTeamMemberId = nextMember.Id,
                FromMemberType = currentMember.TeamMemberType,
                CreatedOn = DateTime.Now,
            });

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            if (!string.IsNullOrWhiteSpace(previousPdfPath))
                _pdfHelper.DeleteGeneratedFile(previousPdfPath, _host);

            var result = Result<ReturnCaseNewsPaperResponse>.Success(
                new ReturnCaseNewsPaperResponse { },
                _sharedLocalizer["CaseNewsPaperReturnedSuccess"]);

            var receivers = new List<string>
    {
        nextMember.UserId.HasValue ? nextMember.UserId.Value.ToString() : string.Empty
    };

            // ── Notification ──
            var LoginUser = await loginUserTask;
            var fullName = LoginUser?.Select(a => $"{a.FirstName} {a.SecondName} {a.ThirdName}").FirstOrDefault();

            var notificationCase = caseEntity != null && caseEntity.Id == newspaper.CaseId
                ? caseEntity : await _unitOfWork.Repository<Case>().GetAllAsNoTracking(x => x.Id == newspaper.CaseId).Include(c => c.CasePersons.Where(p => p.State != State.Deleted)).ThenInclude(p => p.Litigant).FirstOrDefaultAsync(cancellationToken);

            var partiesText = string.Join("\n", notificationCase!.CasePersons
                .Where(x => x.State != State.Deleted)
                .Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));


                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = newspaper.Case.Code },
                        new DynamicFields { FieldTitle = "نوع الصحيفة أو المذكرة", FieldValue = newspaper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "اسم الراد", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "ملاحظات الرد", FieldValue = request.Request.Note },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = newspaper.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                    Receivers = receivers,
                    ActionType = ActionType.ReturnPleading,
                    CaseId = newspaper.CaseId
                };

            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUserId);

            return result;
        }
    }
}
