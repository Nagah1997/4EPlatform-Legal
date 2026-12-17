using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure.Validator;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddProcedure
{
    public class AddProcedureHandler : IRequestHandler<AddProcedureCommand, Result<AddProcedureResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;

        public AddProcedureHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> stringLocalizer,
            INotificationClient notificationClient,
            IHttpContextAccessor httpContext,
            IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            _hosting = hosting;
        }

        /// <summary>
        /// Processes the deposit request for a case newspaper.
        /// Loads the target newspaper with related case/stage data, applies business checks,
        /// updates case status fields, persists changes, and returns the affected case identifier.
        /// </summary>
        /// <param name="request">The command containing newspaper deposit input data.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Task&lt;Result&lt;DepositCaseNewsPaperResponse&gt;&gt; with operation status and updated case id.</returns>
        /// <exception cref="OperationCanceledException">Thrown when the operation is canceled.</exception>

        public async Task<Result<AddProcedureResponse>> Handle(AddProcedureCommand command, CancellationToken cancellationToken)
        {
            // 1. Validate request
            var validation = await new AddProcedureRequestValidator(_stringLocalizer)
                .ValidateAsync(command.Request, cancellationToken);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var request = command.Request;

            // 2. Fetch CaseStage with PleadingStage and Case (with CaseTeamMembers)
            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == request.CaseStageId)
                .Include(x => x.LKPleadingStage)
                .Include(x => x.Case)
                    .ThenInclude(c => c!.CaseTeamMembers)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseStage?.Case is null)
                return Result.NotFound(_stringLocalizer["NotFound"]);

            var caseEntity = caseStage.Case;

            // 3. Determine whether the stage is Execution or Pleading
            var isExecution = caseStage.LKPleadingStage?.IsExecution ?? false;


            // 4. Find the team member: LegalStudy + Main, matching StageTeamMemberType
            var teamMember = caseEntity.CaseTeamMembers.FirstOrDefault(m =>
                m.TeamMemberType == TeamMemberType.LegalStudy &&
                m.teamMemberChangeType == TeamMemberChangeType.Main &&
                (isExecution
                    ? (m.StageTeamMemberType == StageTeamMemberType.All || m.StageTeamMemberType == StageTeamMemberType.Execution)
                    : (m.StageTeamMemberType == StageTeamMemberType.All || m.StageTeamMemberType == StageTeamMemberType.Pleading)));

            if (teamMember is null)
                return Result.Error(_stringLocalizer["TeamMemberNotFound"]);

            // 5. Set CaseMemberProgress to InProgress
            teamMember.CaseMemberProgress = CaseMemberProgress.InProgress;

            // 6. Create the CaseNewsPaper entity
            var newsPaperEntity = new CaseNewsPaper
            {
                CaseId = caseStage.CaseId,
                CaseStageId = request.CaseStageId,
                ExecutionProccessId = request.ExecutionProccessId,
                Description = request.NewsPaperTemplateContent,
                SourceType = SourceType.BOG,
                Note = request.Note,
                CaseNewsPaperType = CaseNewsPaperType.ExecutionProccessMemo,
                CaseStatus = CaseStatus.UnderPreparation,
                CaseTeamMemberId = teamMember.Id,
            };
            if (request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(newsPaperEntity, request.CaseNewsPaperDepartments, _hosting);


            var stuider = caseEntity.CaseTeamMembers.FirstOrDefault(m => m.TeamMemberType == TeamMemberType.LegalStudy && m.teamMemberChangeType == TeamMemberChangeType.Main && isExecution == true && m.IsActive == true);
            if (stuider == null)
                return Result.Error(_stringLocalizer["LegalStudyTeamMemberNotFound"]);
            newsPaperEntity.CaseTeamMemberId = stuider.Id;
            newsPaperEntity.CaseStatus = CaseStatus.UnderStudy;

            if (request.SourceType == SourceType.BOG)
            {
                newsPaperEntity.TemplateId = request.TemplateId;
            }
            else if (request.SourceType == SourceType.Rival)
            {
                await AddAttachmentsAsync(command, newsPaperEntity);
            }



            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(newsPaperEntity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var receivers = new List<string>();
            if (teamMember.UserId.HasValue)
                receivers.Add(teamMember.UserId.Value.ToString());

            if (receivers.Any())
            {
                await _notificationClient.SendManyNotifications(
                    NotificationHelper.CreateCaseNotification(
                        CaseNotificationType.AddProcedure,
                        receivers,
                        caseEntity.Id,
                        _loggedInUser.ToString()));
            }

            return Result.Success(
                new AddProcedureResponse { ProcedureId = newsPaperEntity.Id },
                _stringLocalizer["AddedSuccessfully"]);
        }
        private async Task AddAttachmentsAsync(AddProcedureCommand command, CaseNewsPaper caseNewsPaper)
        {
            var dto = command.Request.ProcedureAttachement;

            var fileUrl = await Upload.UploadFileSmartAsync(
                          dto,
                          _hosting,
                          $"Procedure/{Guid.NewGuid()}procedureAttachments");

            caseNewsPaper.CaseNewsPaperAttachments.Add(new CaseNewsPaperAttachment
            {
                FileUrl = fileUrl,
                FileName = Upload.GetFileName(dto.FileName)
            });

        }
    }
}
