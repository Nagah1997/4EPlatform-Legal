
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.EditCaseWeight
{
    public class EditCaseWeightHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer , ILoginUserValidation _loginUserValidation)
        : IRequestHandler<EditCaseWeightCommand, Result<EditCaseWeightResponse>>
    {
        /// <summary>
        /// Handles updating the case weight.
        /// 
        /// The endpoint performs the following steps:
        /// 1. Validates that the case exists.
        /// 2. Checks if the logged-in user is a member of the case team and has permission to edit.
        /// 4. Updates the case weight.
        /// 
        /// </summary>
        /// <returns>
        /// Returns the CaseId when the update is successful.
        /// </returns>
        public async Task<Result<EditCaseWeightResponse>> Handle(EditCaseWeightCommand request, CancellationToken cancellationToken)
        {
            var caseInfo = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
               .GetAllAsTracking(x => x.Id == request.Request.CaseId)
               .FirstOrDefault();

            if (caseInfo == null)
            {
                return Result<EditCaseWeightResponse>.Error(_sharedLocalizer["NotFound"]);
            }
            var inTeamMemberValidation = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request.Request.CaseId).Compile();
            var checkInTeamMember = caseInfo.CaseTeamMembers.Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                return Result<EditCaseWeightResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }

            caseInfo.Weight = request.Request.Weight;

            await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().UpdateAsync(caseInfo);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<EditCaseWeightResponse>.Success(new EditCaseWeightResponse { CaseId = caseInfo.Id }, _sharedLocalizer["UpdateSuccessfully"]);

        

         }
    }
}
