using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCasePath
{

    public class GetCasePathHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer,
        ILoginUserValidation _loginUserValidation)
        : IRequestHandler<GetCasePathQuery, Result<GetCasePathResponse>>
    {

        /// <summary>
        /// Retrieves the ordered case stages (case path) after validating
        /// case existence and user permissions.
        /// </summary>
        /// <returns>
        /// Returns the ordered list of case stages including status,
        /// creation date, claim status, and index.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the provided CaseId is invalid.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Thrown when the logged-in user does not have permission to access this case.
        /// </exception>
        public async Task<Result<GetCasePathResponse>> Handle(GetCasePathQuery request, CancellationToken cancellationToken)
        {

            var response = new GetCasePathResponse();
            var caseInfo = _unitOfWork.Repository<Domain.Models.CaseModels.Case>()
                .GetAllAsTracking(x => x.Id == request.CaseId)
                .FirstOrDefault();
            if (caseInfo == null)
            {
                return Result<GetCasePathResponse>.Error(_sharedLocalizer["CaseNotFound"]);
            }
            #region checkLoginUserPremission
            var inTeamMemberValidation = _loginUserValidation.IsLoginUserInTeamMebmer(request.CaseId).Compile();
            var checkInTeamMember = caseInfo.CaseTeamMembers.Any(inTeamMemberValidation);
            if (!checkInTeamMember)
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, null, request.CaseId);
            }
            #endregion

            var path = caseInfo.CaseStages.OrderBy(x => x.Index)
                .Select(stage => new CasePathDto
                {
                    CaseStageId = stage.Id,
                    CaseNumber = stage.CaseNumber,
                    CaseStatusId = stage.LkCaseStatusId,
                    CaseStatusNameAr = stage.LkCaseStatus?.NameAr,
                    CaseStatusNameEn = stage.LkCaseStatus?.NameEn,
                    CreatedOn = stage.CreatedOn,
                    Index = stage.Index,
                    IsClaimed = stage.IsClaimed,
                    LKPleadingStageId = stage.LKPleadingStageId,
                    LKPleadingStageNameAr = stage.LKPleadingStage?.NameAr,
                    LKPleadingStageNameEn = stage.LKPleadingStage?.NameEn,
                    DurationDays = stage.FinishedDate.HasValue
                    ? (stage.FinishedDate.Value - stage.CreatedOn).Days < 1 ? (int)(stage.FinishedDate.Value - stage.CreatedOn).TotalHours + _sharedLocalizer["Hour"] : (stage.FinishedDate.Value - stage.CreatedOn).Days + _sharedLocalizer["Day"]
                    : (DateTime.Now - stage.CreatedOn).Days < 1 ? (int)(DateTime.Now - stage.CreatedOn).TotalHours + _sharedLocalizer["Hour"] : (DateTime.Now - stage.CreatedOn).Days + _sharedLocalizer["Day"],
                    NewsPaperData = stage.CaseNewsPapers.Select(news => new NewsPaperData
                    {
                        CaseNewsPaperId = news.Id,
                        NewsPaperName = news.Name,
                        NewsPaperFilePath = news.FilePath,
                        NewsPaperDescription = news.Description,

                    }).ToList()
                }).ToList();
            response.CasePath = path;

            return Result<GetCasePathResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
