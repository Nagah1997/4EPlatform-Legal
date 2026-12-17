
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.Validation;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseSecretLevel
{
    public class EditCaseSecretLevelHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer, ILoginUserValidation _loginUserValidation)
        : IRequestHandler<EditCaseSecretLevelCommand, Result<EditCaseSecretLevelResponse>>
    {
        /// <summary>
        /// Handles updating the case secret level.
        /// 
        /// The endpoint performs the following steps:
        /// 1. Validates that the case exists.
        /// 2. Checks if the logged-in user is a member of the case team and has permission to edit.
        /// 3. Ensures that the new secret level is not lower than the current one.
        /// 4. Updates the case secret level if all validations pass.
        /// 
        /// </summary>
        /// <returns>
        /// Returns the CaseId when the update is successful.
        /// </returns>
        public async Task<Result<EditCaseSecretLevelResponse>> Handle(EditCaseSecretLevelCommand request, CancellationToken cancellationToken)
        {
            var caseInfo = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
               .GetAllAsTracking(x => x.Id == request.Request.CaseId)
               .FirstOrDefault();

            if (caseInfo == null)
            {
                return Result<EditCaseSecretLevelResponse>.Error(_sharedLocalizer["NotFound"]);
            }
            var inTeamMemberValidation = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.Request.CaseId).Compile();
            var checkInTeamMember = caseInfo.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                return Result<EditCaseSecretLevelResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }
            var _secretLevelValidation = new SecretLevelValidation(_sharedLocalizer);

            if (request.Request.LKSecertLevelId != null)
            {
                var result = _secretLevelValidation.CheckSercrtLevel(request.Request.allSeCertLevel, request.Request.LKSecertLevelId.Value, caseInfo.LKSecertLevelId);

                if (result.IsSuccess)
                {
                    caseInfo.LKSecertLevelId = request.Request.LKSecertLevelId.Value;
                }
                else
                {
                    return result;
                }
            }

            caseInfo.LKSecertLevelId = request.Request.LKSecertLevelId;

            await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().UpdateAsync(caseInfo);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<EditCaseSecretLevelResponse>.Success(new EditCaseSecretLevelResponse { CaseId = caseInfo.Id }, _sharedLocalizer["UpdateSuccessfully"]);


        }
    }
}
