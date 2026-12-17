using _4EPlatform.Application.Protos.TransactionCaseProto;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ArchiveCase
{
    public class ArchiveCaseHandler : IRequestHandler<ArchiveCaseCommand, Result<ArchiveCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IWebHostEnvironment _hosting;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly TransactionCaseProtoService.TransactionCaseProtoServiceClient _transactionCaseClient;
        private readonly INotificationClient _notificationClient;
        private readonly IUserClient _userClient;
        public ArchiveCaseHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor,
            IWebHostEnvironment hosting,
            IHttpContextAccessor httpContextAccessor,
            TransactionCaseProtoService.TransactionCaseProtoServiceClient transactionCaseClient,
            INotificationClient notificationClient,
            IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _hosting = hosting;
            this._httpContextAccessor = httpContextAccessor;
            _transactionCaseClient = transactionCaseClient;
            _notificationClient = notificationClient;
            _userClient = userClient;
        }

        /// <summary>
        /// Archives a legal case after validating the logged-in user is the active technical office team member in progress, then updates the case status, finalizes newspaper states, and sends notifications.
        /// </summary>
        public async Task<Result<ArchiveCaseResponse>> Handle(ArchiveCaseCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Handles the process of archiving a case.
            ///
            /// This method validates the incoming request, retrieves the specified case,
            /// and determines whether the logged-in user is the technical office team member
            /// currently responsible for the case and marked as InProgress.
            ///
            /// If the user is authorized, the case status is updated to Archived,
            /// and the current team member's progress is marked as Finished.
            /// A history record is then created to log the case completion action.
            ///
            /// Finally, the updated case data and team member progress are saved
            /// and committed to the database.
            /// </summary>
            /// <param name="request">
            /// Contains the case identifier and an optional referral note associated
            /// with the archive operation.
            /// </param>
            /// <param name="cancellationToken">
            /// A token used to observe cancellation requests.
            /// </param>
            /// <returns>
            /// A result containing the archive case response when the operation succeeds,
            /// or an error result when the request is invalid or the logged-in user
            /// is not authorized to archive the case.
            /// </returns>
            /// 

            if (request == null)
            {
                return Result<ArchiveCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["RequestCannotBeNull"] }));
            }

            var caseCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.State != State.Deleted)
                .Include(x => x.CaseTeamMembers)
                .Include(A => A.CaseStages.Where(s => s.State != State.Deleted && s.CaseStageStatus == CaseStageStatus.Inprogress))
                .FirstOrDefaultAsync(cancellationToken);
            var teamMembers = caseCheck.CaseTeamMembers.ToList();


            var teamMember = teamMembers.FirstOrDefault(x => x.UserId == _loggedInUser && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true);

            if (teamMember?.TeamMemberType == TeamMemberType.TechnicalOffice && teamMember.CaseMemberProgress == CaseMemberProgress.InProgress)
            {
                caseCheck.CaseStatus = CaseStatus.Archived;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;
                caseCheck.ArchiveData = DateTime.Now;
            }

            else
            {
                return Result<ArchiveCaseResponse>.Error(_sharedLocalizer["YouHaveToBeTechnicalOfficeAndInProgress"]);
            }
            if (teamMembers != null)
            {
                foreach (var t in teamMembers)
                {
                    t.CaseMemberProgress = CaseMemberProgress.Finished;
                }
            }
            var LastFinalReport = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsTracking(x => x.CaseId == caseCheck.Id && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport)
                .OrderByDescending(x => x.CreatedOn).FirstOrDefaultAsync(cancellationToken);

            if (LastFinalReport != null && request.Request.NewspaperTemplateContent != null)
            {
                LastFinalReport.Description = request.Request.NewspaperTemplateContent;
                await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(LastFinalReport);
            }

            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseId = caseCheck.Id,
                Note = request.Request.ReferralNote,
                Action = HistoryAction.Completion,
                CaseNewsPaperId = LastFinalReport != null ? LastFinalReport.Id : null,
                TableName = "CaseNewsPaper",
                CreatedBy = _loggedInUser,
                CreatedOn = DateTime.Now,
                FromMemberType = teamMember.TeamMemberType
            });
            var isUpdated = await TryUpdateTransactionCaseStatusAsync(caseCheck);

            if (!isUpdated.IsSuccess)
            {
                return Result<ArchiveCaseResponse>.Error(_sharedLocalizer[isUpdated.Message]);
            }

            await _unitOfWork.Repository<Case>().UpdateAsync(caseCheck);
            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(teamMembers);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            await SendDynamicNotifications(caseCheck, teamMembers, LastFinalReport);

            var response = new ArchiveCaseResponse();

            return Result<ArchiveCaseResponse>.Success(response, _sharedLocalizer["ReferralDoneSuccessfully"]);
        }

        private async Task SendDynamicNotifications(Case caseCheck, List<CaseTeamMember> teamMembers, CaseNewsPaper LastFinalReport)
        {

            var creationDate = caseCheck.UpdatedOn; // أو caseData.CreationDate         
            var EventDateString = creationDate?.ToString("yyyy-MM-dd");
            var EventTimeString = creationDate?.ToString("HH:mm");
            var Litigants = caseCheck.CasePersons.Select(a => a.Litigant.Name).ToList();
            var SummaryOfTheLawsuit = caseCheck.SummaryOfTheLawsuit;
            var users = await _userClient.GetUsersByIds(new List<string> { _loggedInUser.ToString() });

            var user = users.FirstOrDefault();
            await _notificationClient.SendDynamicNotifications(new NotificationService.NotificationsDTO
            {
                ActionType = ActionType.CaseReferred,
                CaseId = caseCheck.TransactionId,
                Receivers = teamMembers?.Where(a => a.UserId != null && (a.TeamMemberType == TeamMemberType.TechnicalOffice || a.TeamMemberType == TeamMemberType.LegalSecretary)).Select(a => a.UserId.ToString()).ToList() ?? new List<string>(),
                DynamicFields = new List<NotificationService.DynamicFields>
                {
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "رقم_القضية",
                        FieldValue = caseCheck.Code ?? "لا يوجد"
                    },
                       new NotificationService.DynamicFields
                    {
                        FieldTitle = "الأطراف",
                        FieldValue =String.Join(", ", Litigants) ?? "لا يوجد",
                    },
                       new NotificationService.DynamicFields
                    {
                        FieldTitle = "ملخص موضوع الدعوى",
                        FieldValue = SummaryOfTheLawsuit ?? "لا يوجد",
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "مختصر منطوق الحكم",
                        FieldValue = caseCheck.Judgment ?? "لا يوجد",
                    },

                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "تاريخ_الحدث",
                        FieldValue =EventDateString ?? "لا يوجد",

                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "وقت_الحدث",
                        FieldValue =EventTimeString ?? "لا يوجد",

                    },

                }
            }, _loggedInUser);
        }

        private async Task<UpdateTransactionCaseStatusResponse> TryUpdateTransactionCaseStatusAsync(Case caseCheck)
        {
            try
            {
                if (caseCheck.TransactionId == null)
                    return new UpdateTransactionCaseStatusResponse { IsSuccess = true, Message = "" };

                var request = new UpdateTransactionCaseStatusRequest()
                {
                    TransactionRelatedStatus = 3,
                    CaseId = caseCheck.Id.ToString(),
                    TransactionId = caseCheck.TransactionId.ToString()
                };

                var response = await _transactionCaseClient.UpdateTransactionCaseStatusAsync(request);

                return response;
            }
            catch (Exception ex)
            {

                throw ex; // فشل بس من غير ما يكسر السيستم
            }
        }
    }
}
