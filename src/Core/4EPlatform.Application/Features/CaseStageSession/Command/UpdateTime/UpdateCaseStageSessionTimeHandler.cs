using _4EPlatform.Application.Helpers.LoginUserValidation;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseStageSession.Command.UpdateTime
{
    public class UpdateCaseStageSessionTimeHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation,
        IHttpContextAccessor _httpContextAccessor,
        INotificationClient _notificationClient,
        IUserClient _userClient)
         : IRequestHandler<UpdateCaseStageSessionTimeCommand, Result<UpdateCaseStageSessionTimeResponse>>
    {
        private readonly Guid _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        /// <summary>
        /// Updates the scheduled date and time of a case stage session after validating case existence and user permissions.
        /// </summary>
        public async Task<Result<UpdateCaseStageSessionTimeResponse>> Handle(UpdateCaseStageSessionTimeCommand request, CancellationToken cancellationToken)
        {
            var Session = _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
            .GetAllAsTracking(x => x.Id == request.Request.SessionId)
            .Include(x => x.CaseStage)
                .ThenInclude(cs => cs.Case)
                    .ThenInclude(c => c.CaseTeamMembers)
            .Include(x => x.CaseStage)
                .ThenInclude(cs => cs.Case)
                    .ThenInclude(c => c.RegulatoryDuration)
             .AsSplitQuery()
            .FirstOrDefault();

            if (Session == null)
                return Result<UpdateCaseStageSessionTimeResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);

            var checkInTeamMember = Session.CaseStage.Case.CaseTeamMembers.Any(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive((Guid)Session.CaseStage.CaseId).Compile());
            if (!checkInTeamMember)
            {
                return Result<UpdateCaseStageSessionTimeResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }

            //لو فيه مراحل تانية اتفتحت بعد المرحلة الحالية
            var currentStageIndex = Session.CaseStage.Index;
            var caseId = Session.CaseStage.CaseId;

            //var hasLaterStages = _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
            //    .GetAllAsTracking(x =>
            //        x.CaseId == caseId &&
            //        x.Index > currentStageIndex &&
            //        !x.IsDeletion &&
            //        x.CaseStageStatus == CaseStageStatus.Inprogress)
            //    .Any();

            //if (hasLaterStages)
            //    return Result<UpdateCaseStageSessionTimeResponse>.Error(_sharedLocalizer["CannotEditSessionLaterStagesExist"]);

            // لو فيه جلسة تانية في نفس المرحلة اتضافت بعد الجلسة دي
            //var hasLaterSessionInSameStage = Session.CaseStage.CaseStageSessions
            //    .Any(s => s.Id != Session.Id &&
            //              s.SessionDate > Session.SessionDate);

            //if (hasLaterSessionInSameStage)
            //    return Result<UpdateCaseStageSessionTimeResponse>.Error(_sharedLocalizer["CannotEditSessionLaterSessionExist"]);


            // لو تاريخ الجلسة اليوم أو في الماضي
            var sessionDateTime = Session.SessionDate;
            if (sessionDateTime != null && sessionDateTime.Date <= DateTime.Today && Session.sessionStatus == SessionStatus.InProgress)
                return Result<UpdateCaseStageSessionTimeResponse>.Error(_sharedLocalizer["CannotEditPassedSession"]);

            Session.SessionDate = request.Request.SessionDate;
            Session.SessionTime = request.Request.SessionTime;
            Session.DateExchangeMemo = request.Request.DateExchangeMemo;
            Session.Reason = request.Request.Reason;

           
            var @case = Session.CaseStage.Case;
            if (@case.RegulatoryDuration.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes)
            {
                @case.ToRegulatoryDuration = request.Request.DateExchangeMemo;
            }

            await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().UpdateAsync(Session);
            await _unitOfWork.Repository<Case>().UpdateAsync(@case);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = Session.CaseStage.Case.CaseTeamMembers.Where(a => a.TeamMemberType == TeamMemberType.LegalSecretary || a.TeamMemberType == TeamMemberType.LegalSupervisor || a.TeamMemberType == TeamMemberType.LegalStudy || a.TeamMemberType == TeamMemberType.LegalRepresntor).Select(a => a.UserId.ToString()).ToList();

            var LoginUser = await _userClient.GetUsersByIds(new List<string> { _loggedInUserId.ToString() });
            var fullName = LoginUser?.Select(a => $"{a.FirstName} {a.SecondName} {a.ThirdName}").FirstOrDefault();

            var partiesText = string.Join("\n", Session.CaseStage.Case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = new List<DynamicFields>
                    {
                        new DynamicFields { FieldTitle = "رقم القضية", FieldValue = Session.CaseStage.Case.Code },
                        new DynamicFields { FieldTitle = "رقم الجلسة", FieldValue = Session.Id.ToString() },
                        new DynamicFields { FieldTitle = "تاريخ ووقت الجلسة الجديد", FieldValue = (Session.SessionDate.Date + Session.SessionTime).ToString("dd/MM/yyyy hh:mm tt") },

                        new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                        new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = Session.CaseStage.Case.SummaryOfTheLawsuit },
                        new DynamicFields { FieldTitle = "تاريخ الحدث",FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new DynamicFields { FieldTitle = "وقت الحدث",FieldValue = DateTime.Now.ToString("hh:mm tt") },
                    },
                Receivers = receivers,
                ActionType = ActionType.UpdateSessionTiming,
                CaseId = Session.CaseStage.CaseId

            };
            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUserId);

            return Result<UpdateCaseStageSessionTimeResponse>.Success(new UpdateCaseStageSessionTimeResponse(), _sharedLocalizer["UpdateSuccessfully"]);
        }
    }
}
