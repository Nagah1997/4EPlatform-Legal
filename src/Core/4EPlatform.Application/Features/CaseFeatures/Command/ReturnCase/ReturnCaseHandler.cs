using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReturnCase
{
    public class ReturnCaseHandler : IRequestHandler<ReturnCaseCommand, Result<ReturnCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IWebHostEnvironment _hosting;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly INotificationClient _notificationClient;
        private readonly IPdfHelper _pdfHelper;

        public ReturnCaseHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor,
            IWebHostEnvironment hosting,
            IHttpContextAccessor httpContextAccessor,
            ITeamMemberRefeeral teamMemberReferral,
            INotificationClient notificationClient,
            IPdfHelper pdfHelper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _hosting = hosting;
            this._httpContextAccessor = httpContextAccessor;
            _teamMemberReferral = teamMemberReferral;
            _notificationClient = notificationClient;
            _pdfHelper = pdfHelper;
        }

        /// <summary>
        /// Returns a legal case to the previous handler or stage, validating the logged-in user authorization and updating case and team member statuses accordingly.
        /// </summary>
        public async Task<Result<ReturnCaseResponse>> Handle(ReturnCaseCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Handles the process of returning a session report to a selected team member.
            ///
            /// This method validates the incoming request, checks that the related case exists,
            /// and identifies both the logged-in team member and the target team member within
            /// the case workflow.
            ///
            /// Based on the role of the current team member, it verifies whether the selected
            /// next team member is valid for the return action. If the workflow rules are satisfied,
            /// it updates the case status to Returned, marks the current team member as Finished,
            /// and sets the appropriate next team member's progress to InProgress.
            ///
            /// If a referral note is provided, a return referral record is created for the target
            /// team member. The method also logs the return action in the history table,
            /// updates the case and team member records, and persists all changes to the database.
            /// </summary>
            /// <param name="request">
            /// Contains the case identifier, the target team member identifier,
            /// and an optional referral note for the return action.
            /// </param>
            /// <param name="cancellationToken">
            /// A token used to cancel the operation if requested.
            /// </param>
            /// <returns>
            /// A result containing the return session report response when the operation succeeds,
            /// or an error result when the request is invalid, the case is not found,
            /// or the selected next team member does not satisfy the workflow rules.
            /// </returns>
            if (request == null)
            {
                return Result<ReturnCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["RequestCannotBeNull"] }));
            }


            var caseCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.State != State.Deleted)
                .Include(x => x.CaseNewsPapers.Where(c => c.CaseNewsPaperType == CaseNewsPaperType.FinalReport))
                .FirstOrDefaultAsync(cancellationToken);
            if (caseCheck == null)
            {
                return Result<ReturnCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["CaseNotFound"] }));
            }

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.Request.CaseId);

            var teamMembers = caseCheck.CaseTeamMembers.ToList();


            var teamMember = teamMembers.FirstOrDefault(x => x.UserId == _loggedInUser && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
            var nextMember = teamMembers.FirstOrDefault(x => x.Id == request.Request.TeamMemberId && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);

            if (teamMember?.TeamMemberType == TeamMemberType.TechnicalOffice)
            {
                if (nextMember?.TeamMemberType != TeamMemberType.LegalSecretary && nextMember?.TeamMemberType != TeamMemberType.LegalSupervisor)
                {
                    return Result<ReturnCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["NextTeamMemberHasToBeLegalSecretaryOrLegalSupervisor"] }));
                }

                caseCheck.CaseStatus = CaseStatus.Returned;
                caseCheck.CaseNewsPapers.FirstOrDefault().CaseStatus = CaseStatus.Returned;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;
                //nextMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                nextMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            }

            else if (teamMember?.TeamMemberType == TeamMemberType.LegalSupervisor)
            {
                if (nextMember?.TeamMemberType != TeamMemberType.LegalSecretary)
                {
                    return Result<ReturnCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["NextTeamMemberHasToBeLegalSecretary"] }));
                }

                caseCheck.CaseStatus = CaseStatus.Returned;
                caseCheck.CaseNewsPapers.FirstOrDefault().CaseStatus = CaseStatus.Returned;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;
                //nextMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                nextMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            }



            if (!string.IsNullOrWhiteSpace(request.Request.ReferralNote) && nextMember != null)
            {
                await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                {
                    CaseId = caseCheck.Id,
                    Note = request.Request.ReferralNote,
                    MemberAction = MemberAction.Return,
                    UserId = nextMember.UserId.GetValueOrDefault(),
                    TeamMemberType = nextMember.TeamMemberType,
                    FreomTeammemberType = CurentMemberReferral,
                    CreatedBy = _loggedInUser,
                    CreatedOn = DateTime.Now,
                });
            }

            var LastFinalReport = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsTracking(x => x.CaseId == caseCheck.Id && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport).OrderByDescending(x => x.CreatedOn).FirstOrDefaultAsync(cancellationToken);

            if (LastFinalReport != null && !string.IsNullOrWhiteSpace(request.Request.Description) &&
                !request.Request.Description.Equals(LastFinalReport.Description, StringComparison.OrdinalIgnoreCase))
            {
                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(new CaseNewsPaperComment
                {
                    CaseNewsPaperId = LastFinalReport.Id,
                    Comment = LastFinalReport.Description ?? "",
                    CommentType = CommentType.PreviosVersion,
                    CommentPreviosType = CommentPreviosType.Returned,
                });

                LastFinalReport.Description = request.Request.Description;
            }

            // The returned final report is no longer approved: drop its generated PDF (regenerated on re-approval).
            // Only editor-based reports (TemplateId != null) own a generated file.
            string? stalePdfPath = null;
            if (LastFinalReport != null && LastFinalReport.TemplateId != null && PdfHelper.IsGeneratedPath(LastFinalReport.FilePath))
            {
                stalePdfPath = LastFinalReport.FilePath;
                LastFinalReport.FilePath = null;
            }

            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseId = caseCheck.Id,
                Note = request.Request.ReferralNote,
                Action = HistoryAction.Returned,
                ToTeamMemberId = nextMember?.Id,
                FromMemberType = teamMember?.TeamMemberType,
                CaseNewsPaperId = LastFinalReport != null ? LastFinalReport.Id : null,
                TableName = "CaseNewsPaper",
                CreatedBy = _loggedInUser,
                CreatedOn = DateTime.Now,

            });
            await _unitOfWork.Repository<Case>().UpdateAsync(caseCheck);
            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(teamMembers);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // Delete the stale PDF only after the change is safely persisted.
            if (stalePdfPath != null)
                _pdfHelper.DeleteGeneratedFile(stalePdfPath, _hosting);

            if (nextMember != null && (nextMember.TeamMemberType == TeamMemberType.LegalSecretary || nextMember.TeamMemberType == TeamMemberType.LegalSupervisor))
            {
                await SendDynamicNotifications(request, caseCheck, nextMember);

            }

            var response = new ReturnCaseResponse();

            return Result<ReturnCaseResponse>.Success(response, _sharedLocalizer["ReturnDoneSuccessfully"]);
        }

        private async Task SendDynamicNotifications(ReturnCaseCommand request, Case caseCheck, CaseTeamMember teamMember)
        {
            var creationDate = DateTime.Now;
            var EventDateString = creationDate.ToString("yyyy-MM-dd");
            var EventTimeString = creationDate.ToString("HH:mm");
            var Litigants = caseCheck.CasePersons.Select(a => a.Litigant.Name).ToList();
            var SummaryOfTheLawsuit = caseCheck.SummaryOfTheLawsuit;

            await _notificationClient.SendDynamicNotifications(new NotificationService.NotificationsDTO
            {
                ActionType = ActionType.ReturnFinalReport,
                CaseId = caseCheck.Id,
                Receivers = new List<string>() { teamMember.UserId?.ToString() ?? Guid.Empty.ToString() },
                DynamicFields = new List<NotificationService.DynamicFields>
                {
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "رقم_القضية",
                        FieldValue = caseCheck.Id.ToString()
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "تاريخ_الحدث",
                        FieldValue =EventDateString,

                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "وقت_الحدث",
                        FieldValue =EventTimeString,

                    },
                       new NotificationService.DynamicFields
                    {
                        FieldTitle = "الأطراف",
                        FieldValue =String.Join(", ", Litigants),
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "ملخص_القضية",
                        FieldValue = SummaryOfTheLawsuit,
                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "ملاحظات_الرد",
                        FieldValue = request.Request.ReferralNote?? "",
                    }
                }
            }, _loggedInUser);
        }
    }
}
