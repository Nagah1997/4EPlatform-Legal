using _4EPlatform.Application.Helpers.Extensions;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Mapping.CaseMapping;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseDetailsForTeamProcessing
{
    /// <summary>
    /// Handles the retrieval of case details for team processing with authorization checks.
    /// Validates that the requesting user is either the case creator, a team member, 
    /// or has appropriate secret level access before returning the case details with mapped external data.
    /// </summary>
    public class GetCaseDetailsForTeamProcessingHandler : IRequestHandler<GetCaseDetailsForTeamProcessingQuery, Result<GetCaseDetailsForTeamProcessingResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICaseMappingDto _caseMappingDto;
        private readonly Guid _loggedInUserId;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation _loginUserValidation;


        public GetCaseDetailsForTeamProcessingHandler(IUnitOfWork unitOfWork, ICaseMappingDto caseMappingDto, IHttpContextAccessor httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _caseMappingDto = caseMappingDto;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _sharedLocalizer = sharedLocalizer;
            _loginUserValidation = loginUserValidation;
        }

        /// <summary>
        /// Retrieves case details for team processing after performing authorization validation.
        /// Checks if user is case creator, team member, or has required secret level access.
        /// </summary>
        /// <param name="request">The query request containing the case ID</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Task<Result<GetCaseDetailsForTeamProcessingResponse>></returns>
        /// <exception cref="OperationCanceledException">Thrown when the operation is cancelled</exception>

        public async Task<Result<GetCaseDetailsForTeamProcessingResponse>> Handle(GetCaseDetailsForTeamProcessingQuery request, CancellationToken cancellationToken)
        {
            var caseAuthCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(c => c.Id == request.Request.CaseId)
                .Select(c => new
                {
                    c.Id,
                    c.LKSecertLevelId,
                    IsCreatorOrTeamMember = c.CreatedBy == _loggedInUserId || 
                                           c.CaseTeamMembers.Any(tm => tm.UserId == _loggedInUserId)
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (caseAuthCheck == null)
                return Result<GetCaseDetailsForTeamProcessingResponse>.Success(new GetCaseDetailsForTeamProcessingResponse(),
                    _sharedLocalizer["NotFound"]);

            if (!caseAuthCheck.IsCreatorOrTeamMember)
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null,caseAuthCheck.LKSecertLevelId,null);
            }


            var caseDetailsDto = await _unitOfWork.Repository<Case>()
                 .GetAllAsNoTracking(c => c.Id == request.Request.CaseId)
                 .ToCaseDetailsDto()
                 .FirstOrDefaultAsync(cancellationToken);

            if (caseDetailsDto == null)
                return Result<GetCaseDetailsForTeamProcessingResponse>.Success(new GetCaseDetailsForTeamProcessingResponse(),
                    _sharedLocalizer["NotFound"]);

            await _caseMappingDto.MapExternalData(caseDetailsDto);

            return Result<GetCaseDetailsForTeamProcessingResponse>
                .Success(new GetCaseDetailsForTeamProcessingResponse { Dto = caseDetailsDto },
                _sharedLocalizer["RetriviedSuccessfully"]);
        }
    }
}
