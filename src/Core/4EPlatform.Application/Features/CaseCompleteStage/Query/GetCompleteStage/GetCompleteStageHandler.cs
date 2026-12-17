using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStage.Query.GetCompleteStage
{
    public class GetCompleteStageHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation)
        : IRequestHandler<GetCompleteStageQuery, Result<GetCompleteStageResponse>>
    {

        /// <summary>
        /// Retrieves the completion stage details for a given case and pleading stage ID,
        /// including judge name, stage status, court details, and related newspaper documents.
        /// </summary>
        public async Task<Result<GetCompleteStageResponse>> Handle(GetCompleteStageQuery request, CancellationToken cancellationToken)
        {

            var caseInfo = _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.CaseId)
                .FirstOrDefault();

            if (caseInfo == null)
            {
                return Result<GetCompleteStageResponse>.Error(_sharedLocalizer["CaseNotFound"]);
            }

            #region checkLoginUserPremission

            var inTeamMemberValidation = _loginUserValidation
                .IsLoginUserInTeamMebmer(request.CaseId)
                .Compile();

            var checkInTeamMember = caseInfo.CaseTeamMembers
                .Any(inTeamMemberValidation);

            if (!checkInTeamMember)
            {
                if (!checkInTeamMember)
                {
                    await _loginUserValidation
                    .CheckLoginUserSecretLevel(null, null, request.CaseId);
                }
            }

            #endregion

            var caseStage = _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x =>
                    x.CaseId == request.CaseId &&
                    x.LKPleadingStageId == request.PleadingStageId)
                .FirstOrDefault();

            if (caseStage == null)
            {
                return Result<GetCompleteStageResponse>
                    .Error(_sharedLocalizer["NotFound"]);
            }

            var response = new GetCompleteStageResponse
            {
                CaseStageId = caseStage.Id,
                JudgeName = caseStage.JudgeName,
                CaseStageStatus = caseStage.CaseStageStatus,

                PleadingStageId = caseStage.LKPleadingStageId,
                PleadingStageNameAr = caseStage.LKPleadingStage?.NameAr,
                PleadingStageNameEn = caseStage.LKPleadingStage?.NameEn,

                CaseStatusId = caseStage.LkCaseStatusId,
                CaseStatusNameAr = caseStage.LkCaseStatus?.NameAr,
                CaseStatusNameEn = caseStage.LkCaseStatus?.NameEn
            };

            return Result<GetCompleteStageResponse>
                .Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}