using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.DepositeCaseNewsPaper
{
    public class DepositCaseNewsPaperHandler : IRequestHandler<DepositCaseNewsPaperCommand, Result<DepositCaseNewsPaperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly IUserClient _userClient;
        private readonly Guid _loggedInUserId;

        public DepositCaseNewsPaperHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IStringLocalizer<SharedResource> resourceLocalizer, INotificationClient notificationClient, IUserClient userClient)
        {
            _unitOfWork = unitOfWork;
            _ResourceLocalizer = resourceLocalizer;
            _notificationClient = notificationClient;
            _userClient = userClient;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }

        /// <summary>
        /// Processes the deposit operation for a case newspaper.
        /// Validates existence of the newspaper and its case, ensures the current newspaper status
        /// allows deposit, updates the related case status, persists changes, and returns the updated case identifier.
        /// </summary>
        /// <param name="request">The command containing the target newspaper identifier.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>
        /// A result containing:
        /// - NotFound when the newspaper does not exist.
        /// - Error when the case is missing or newspaper is not approved for deposit.
        /// - Success with the updated case identifier when the operation completes.
        /// </returns>
        /// <exception cref="OperationCanceledException">Thrown when the operation is canceled.</exception>

        public async Task<Result<DepositCaseNewsPaperResponse>> Handle(DepositCaseNewsPaperCommand request, CancellationToken cancellationToken)
        {
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request.Request.NewspaperId)
                .Include(x => x.Case)
                .Include(x => x.CaseStage)
                .ThenInclude(cs => cs!.LkCaseStatus)
                .Include(x => x.CaseStage)
                .ThenInclude(cs => cs!.LKPleadingStage)
                .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result<DepositCaseNewsPaperResponse>.NotFound(_ResourceLocalizer["NotFound"]);

            if (newspaper.Case == null)
                return Result<DepositCaseNewsPaperResponse>.Error(_ResourceLocalizer["CaseNotFound"]);

            if (newspaper.CaseStatus != CaseStatus.ApprovedForDeposit)
                return Result<DepositCaseNewsPaperResponse>.Error(_ResourceLocalizer["NotApprovedForDeposit"]);

            if (newspaper.CaseStage == null || newspaper.CaseStage.LkCaseStatus == null)
                return Result<DepositCaseNewsPaperResponse>.Error(_ResourceLocalizer["CaseStatusNotFound"]);

            if (newspaper.CaseStage.LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                newspaper.Case.CaseStatus = CaseStatus.AwaitingCourtResponse;
            else
                newspaper.Case.CaseStatus = CaseStatus.UnderFollowUp;


            if (newspaper.CaseStage.LKPleadingStageId.HasValue && newspaper.CaseStage.LKPleadingStage != null)
            {
                if (newspaper.CaseStage.LKPleadingStage.IsExecution)
                    newspaper.Case.ExecutionStatus = ExecutionStatus.PlaceConsideration;
                else
                    newspaper.Case.PleadingStatus = PleadingStatus.PlaceConsideration;
            }

            newspaper.CaseStatus = CaseStatus.Deposited;
            //newspaper.CaseStage.CaseNumber = request.Request.CaseNumber;
            newspaper.DepositDate = DateTime.Now;

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = newspaper.Case.CaseTeamMembers.Where(a => a.TeamMemberType == TeamMemberType.LegalSecretary || a.TeamMemberType == TeamMemberType.LegalSupervisor).Select(a => a.UserId.ToString()).ToList();

            var LoginUser = await _userClient.GetUsersByIds(new List<string> { _loggedInUserId.ToString() });
            var fullName = LoginUser?.Select(a => a.FirstName + a.SecondName + a.ThirdName).FirstOrDefault();

            var partiesText = string.Join("\n", newspaper.Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = newspaper.Case.Code },
                        new DynamicFields { FieldTitle = "نوع الصحيفة أو المذكرة", FieldValue = newspaper.SourceType.ToString() },
                        new DynamicFields { FieldTitle = "اسم الممثل المودع", FieldValue = fullName },
                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = newspaper.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                Receivers = receivers,
                ActionType = ActionType.ConfirmPleadingFiling,
                CaseId = newspaper.CaseId

            };
            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUserId);


            return Result<DepositCaseNewsPaperResponse>.Success(
                new DepositCaseNewsPaperResponse { CaseId = newspaper.Case.Id },
                _ResourceLocalizer["UpdatedSuccessfully"]);
        }
    }
}
