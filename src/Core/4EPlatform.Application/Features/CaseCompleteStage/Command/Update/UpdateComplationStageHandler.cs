using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseCompleteStage.Command.Update
{
    public class UpdateComplationStageHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation) : IRequestHandler<UpdateComplationStageCommand, Result<UpdateComplationStageResponse>>
    {
        /// <summary>
        /// Updates completion stage details for a case stage (such as court area, judge name, pleading stage, and case number)
        /// after validating user permissions and case team membership.
        /// </summary>
        public async Task<Result<UpdateComplationStageResponse>> Handle(
            UpdateComplationStageCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
                var req = request.Request;
                var userId = Guid.Empty;
                var casestage = _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
               .GetAllAsTracking(x => x.Id == req.Id)
               .FirstOrDefault();
                if (casestage == null)
                {
                    return Result<UpdateComplationStageResponse>.Error(_sharedLocalizer["CaseStageNotFound"]);
                }
                #region checkLoginUserPremission
                var inTeamMemberValidation = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(req.CaseId).Compile();
                var checkInTeamMember = casestage.Case.CaseTeamMembers.Any(inTeamMemberValidation);
                if (!checkInTeamMember)
                {
                    if (!checkInTeamMember)
                    {
                        await _loginUserValidation.CheckLoginUserSecretLevel(null, null, req.CaseId);
                    }
                }
                #endregion
                casestage.CourtAreaId = req.CourtAreaId ?? casestage.CourtAreaId;
                casestage.JudgeName = req.JudgeName ?? casestage.JudgeName;
                casestage.LKPleadingStageId = req.LKPleadingStageId;
                casestage.CaseId = req.CaseId;
                casestage.CaseNumber = req.Code;

                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(casestage);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();



                return Result<UpdateComplationStageResponse>.Success(
                    new UpdateComplationStageResponse() { },
                _sharedLocalizer["UpdatedSuccessfully"]);
            }
            catch (Exception) { throw; }
        }
    }
}