using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageSession.Command.Remove
{
    public class RemoveRemoveCaseStageSessionHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer, ILoginUserValidation _loginUserValidation) : IRequestHandler<RemoveCaseStageSessionCommand, Result<RemoveCaseStageSessionResponse>>
    {
        /// <summary>
        /// Soft-deletes a case stage session record after verifying existence and user authorization.
        /// </summary>
        public async Task<Result<RemoveCaseStageSessionResponse>> Handle(RemoveCaseStageSessionCommand request, CancellationToken cancellationToken)
        {
            var Session = _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsTracking(x => x.Id == request.SessionId)
                .Include(x=>x.CaseStage)
                .ThenInclude(x=>x.Case)
                .FirstOrDefault();
            
            if (Session == null)
                return Result<RemoveCaseStageSessionResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);
            
            if (Session.CaseStage.LKPleadingStage != null && Session.CaseStage.LKPleadingStage.pleadingType == pleadingType.Implement)
                return Result<RemoveCaseStageSessionResponse>.Error(_sharedLocalizer["CannotDeleteSessionInImplementStage"]);
            
            var checkInTeamMember = Session.CaseStage.Case.CaseTeamMembers
                .Any(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive((Guid)Session.CaseStage.CaseId).Compile());

            if (!checkInTeamMember)
                return Result<RemoveCaseStageSessionResponse>.Error(_sharedLocalizer["DontHavePermission"]);

            if (Session.sessionStatus != SessionStatus.Finished)
                return Result<RemoveCaseStageSessionResponse>.Error(_sharedLocalizer["CannotDeleteSessionNotFinished"]);

            Session.State = State.Deleted;

            await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().UpdateAsync(Session);

            if (request.Note != null)
            {
                var history = new History
                {
                    CaseStageId = Session.CaseStageId,
                    CaseId = Session.CaseStage.CaseId,
                    TableName = "CaseStageSession",
                    Action = HistoryAction.Delete,
                    FromMemberType = Session.CaseStage.Case.CaseTeamMembers.Select(a => a.TeamMemberType).FirstOrDefault(),
                    Note = request.Note
                };

                await _unitOfWork.Repository<History>().AddAsync(history);

            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<RemoveCaseStageSessionResponse>.Success(new RemoveCaseStageSessionResponse(), _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}
