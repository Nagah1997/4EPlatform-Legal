

using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
namespace _4EPlatform.Application.Features.CaseFeatures.Command.ExecutionCase
{
    public class ExecutionCaseHandler : IRequestHandler<ExecutionCaseCommand, Result<ExecutionCaseResponse>>
    {
        private readonly IUnitOfWork _unit;
        private IStringLocalizer<SharedResource> _localizer;
        private readonly Guid _loggedInUser;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly INotificationClient _notificationClient;

        public ExecutionCaseHandler(IUnitOfWork unit, ITeamMemberRefeeral teamMemberReferral, IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContext, INotificationClient notificationClient)
        {
            _unit = unit;
            _localizer = localizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            _teamMemberReferral = teamMemberReferral;
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Handles the execution process of a case by updating all related in-progress stages
        /// to finished status in a single database operation.
        /// </summary>
        /// <remarks>
        /// This method retrieves the target CaseStage along with all associated stages
        /// that are currently marked as "Inprogress" for the same CaseId.
        /// 
        /// If the specified CaseStage does not exist, a NotFound result is returned.
        /// If the CaseStage is not marked for execution, an error result is returned.
        /// 
        /// Upon successful validation, all in-progress stages are updated to "Finished",
        /// and their FinishedDate is set to the current UTC time. Changes are then persisted
        /// using a unit of work pattern with transaction support.
        /// </remarks>
        /// <param name="request">
        /// The command containing the CaseStage identifier required to execute the case.

        /// <returns>
        /// A successful result containing <see cref="ExecutionCaseResponse"/> if the operation completes,
        /// otherwise a failure result indicating the reason.
        /// </returns>
        public async Task<Result<ExecutionCaseResponse>> Handle(ExecutionCaseCommand request, CancellationToken cancellationToken)
        {
            var result = await _unit.Repository<Domain.Models.CaseModels.CaseStage>()
    .GetAllAsTracking(x => x.Id == request.Request.CaseStageID)
    .Select(x => new
    {
        CaseEntity = x,
        Stages = _unit.Repository<Domain.Models.CaseModels.CaseStage>()
            .GetAllAsTracking()
            .Where(s => s.CaseId == x.CaseId && s.CaseStageStatus == CaseStageStatus.Inprogress)
            .ToList()
    })
    .FirstOrDefaultAsync(cancellationToken);

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(result.CaseEntity.CaseId ?? Guid.Empty);

            if (result == null)
                return Result.NotFound(_localizer["NotFound"]);


            if (!result.CaseEntity.IsExecution)
                return Result.Error(_localizer["NotExecution"]);

            if (result.Stages.Any(a => a.CaseStageSessions.Any(a => a.sessionStatus == SessionStatus.InProgress)))
                return Result.Error(_localizer["OneSessionStillInprogress"]);

            var stages = result.Stages;
            foreach (var i in stages)
            {
                i.CaseStageStatus = CaseStageStatus.Finished;
                i.FinishedDate = DateTime.Now;
            }
            await _unit.Repository<Domain.Models.CaseModels.CaseStage>().UpdateRangeAsync(stages);

            if (request.Request.Note != null)
            {

                await _unit.Repository<CaseReferral>().AddAsync(new CaseReferral
                {
                    Id = Guid.NewGuid(),
                    CaseId = result.CaseEntity.CaseId ?? Guid.Empty,
                    Note = request.Request.Note,
                    MemberAction = Domain.MemberAction.Referral,
                    UserId = _loggedInUser,
                    FreomTeammemberType = CurentMemberReferral,
                    TeamMemberType = _unit.Repository<CaseTeamMember>().GetAllNoTracking().
                    FirstOrDefault(x => x.UserId == _loggedInUser && x.CaseId == result.CaseEntity.CaseId)?.TeamMemberType,
                    CreatedBy = _loggedInUser,
                    CreatedOn = DateTime.Now,
                });
            }

            await _unit.SaveChangesAsync();
            await _unit.CommitAsync();

            await SendDynamicNotifications(result.CaseEntity.CaseId ?? Guid.Empty, result.CaseEntity,cancellationToken);

            return Result.Success(new ExecutionCaseResponse(), _localizer["UpdatedSuccessfully"]);


        }

        private async Task SendDynamicNotifications(Guid CaseId, Domain.Models.CaseModels.CaseStage caseStage, CancellationToken cancellationToken)
        {
            var oppositeStageType = caseStage.IsExecution ? StageTeamMemberType.Pleading : StageTeamMemberType.Execution;

            var caseModel = await _unit.Repository<Case>()
                .GetAllAsNoTracking(x => x.Id == CaseId)
                .Include(c => c.CaseTeamMembers)
                .Include(c => c.CasePersons).ThenInclude(p => p.Litigant)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseModel != null)
            {
                var partiesText = string.Join("\n", caseModel.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

                var receiversList = caseModel.CaseTeamMembers
                    .Where(x => x.UserId.HasValue && x.IsActive&& x.StageTeamMemberType != oppositeStageType)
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
                        }
                    };

                var NotificationReq = new NotificationsDTO()
                {
                    DynamicFields = DynamicFields,
                    Receivers = receiversList,
                    ActionType = ActionType.ExecutionCompleted,
                    CaseId = caseModel.Id,
                };

                await _notificationClient.SendDynamicNotifications(NotificationReq,_loggedInUser);
            }
        }
    }
}


