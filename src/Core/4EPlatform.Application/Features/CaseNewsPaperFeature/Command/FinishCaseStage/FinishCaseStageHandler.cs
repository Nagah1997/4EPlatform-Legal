namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.NotObjection
{
    public class FinishCaseStageHandler : IRequestHandler<FinishCaseStageCommand, Result<FinishCaseStageReponse>>
    {
        private readonly IUnitOfWork _unit;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly INotificationClient _notificationClient;
   

        public FinishCaseStageHandler(
            IUnitOfWork unit,
            IStringLocalizer<SharedResource> localizer,
            INotificationClient notificationClient)
        {
            _unit = unit;
            _localizer = localizer;
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Handles the NotObjection command by locating the case associated with the provided CaseStageId,
        /// marking the case as finished, updating its status to AwaitingFinalReport, and setting the pleading status to finished.
        /// It also updates the progress of active main team members, where LegalSecretaries remain InProgress
        /// and all other members are marked as Finished. Finally, the changes are saved and committed.
        /// </summary>
        /// <param name="request">The command containing the CaseStageId used to identify the related case.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// Returns a successful result with a NotObjectionResponse if the update is completed,
        /// or a NotFound result if no matching case is found.
        /// </returns>

        public async Task<Result<FinishCaseStageReponse>> Handle(FinishCaseStageCommand request, CancellationToken cancellationToken)
        {
           
           var caseStage =await _unit.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(a=>a.Id==request.Request.CaseStageID)
                .Include(a => a.Case)
                .FirstOrDefaultAsync(cancellationToken);
            
            if(caseStage == null)
                return Result.NotFound(_localizer["CaseStageNotFound"]);
            
            caseStage.CaseStageStatus = CaseStageStatus.Finished;
            caseStage.FinishedDate= DateTime.Now;
            var Case = caseStage.Case;
          
            if (Case == null)
                return Result.NotFound(_localizer["CaseNotFound"]);

            Case.FromRegulatoryDuration = null;
            Case.ToRegulatoryDuration = null;
            Case.RegulatoryDuration = null;

            Case.CaseStatus = CaseStatus.AwaitingFinalReport;
            Case.PleadingStatus = PleadingStatus.finished;

            CaseTeamMember? legalSecretaryMember = null;
            foreach (var item in Case.CaseTeamMembers.Where(t => t.IsActive && t.teamMemberChangeType == TeamMemberChangeType.Main))
            {
                if (legalSecretaryMember == null && item.TeamMemberType == TeamMemberType.LegalSecretary)
                {
                    legalSecretaryMember = item;
                    item.CaseMemberProgress = CaseMemberProgress.InProgress;
                    continue;
                }

                item.CaseMemberProgress = CaseMemberProgress.Finished;
            }

            if (legalSecretaryMember == null)
                return Result<FinishCaseStageReponse>.Error(_localizer["LegalSecretaryMemberNotFound"]);

            await _unit.Repository<Case>().UpdateAsync(Case);
            await _unit.SaveChangesAsync();
            await _unit.CommitAsync();

            await _notificationClient.SendManyNotifications(
                NotificationHelper.CreateCaseNotification(
                    CaseNotificationType.ReturnNewsPaper,
                    new List<string> { legalSecretaryMember.UserId.ToString() },
                    Case.Id,
                    null));

            return Result.Success(new FinishCaseStageReponse(), _localizer["UpdatedSuccessfully"]);
        }
    }
}
