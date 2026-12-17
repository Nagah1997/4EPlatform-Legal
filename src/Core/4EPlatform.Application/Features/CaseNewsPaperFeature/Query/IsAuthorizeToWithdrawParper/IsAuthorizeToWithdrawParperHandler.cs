using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.IsAuthorizeToWithdrawParper
{
    public class IsAuthorizeToWithdrawParperHandler : IRequestHandler<IsAuthorizeToWithdrawParperQuery, Result<IsAuthorizeToWithdrawParperResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private ResponsePagination _responsePagination;
        private readonly ILoginUserValidation _loginUserValidation;

        public IsAuthorizeToWithdrawParperHandler(
                                       IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IHttpContextAccessor _httpContextAccessor,
                                       ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = ResourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _responsePagination = new ResponsePagination();
            _loginUserValidation = loginUserValidation;
        }

        /// <summary>
        /// Checks whether the logged-in user is authorized to withdraw a specific case newspaper based on team membership and case status.
        /// </summary>
        public async Task<Result<IsAuthorizeToWithdrawParperResponse>> Handle(IsAuthorizeToWithdrawParperQuery request, CancellationToken cancellationToken)
        {
            var teamMemberRepo = _unitOfWork.Repository<CaseTeamMember>();

            // ── 1. Load the CaseNewsPaper ────────────────────────────────────────────
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.Id == request._request.CaseNewsPaperId
                                  &&
                                  x.SourceType == SourceType.BOG
                                  //&& !x.IsFinished && x.CaseStatus != CaseStatus.Approved
                                  //&& x.CaseStatus != CaseStatus.ApprovedForDeposit
                                  //&& x.CaseTeamMemberId != null
                                  )
                .Include(x => x.Case)
                .FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized=false});

            if (newspaper.CaseTeamMemberId == null && newspaper.IsFinished)
            {
                if (newspaper.CaseNewsPaperType == CaseNewsPaperType.NewPaper && newspaper.CaseStatus != CaseStatus.ApprovedForDeposit)
                    return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = false });

                if (newspaper.CaseNewsPaperType != CaseNewsPaperType.NewPaper && newspaper.CaseStatus != CaseStatus.Approved)
                    return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = true });
            }

            // ── 2. Get Last History Record For This Newspaper ────────────────────────
            var lastHistory = await _unitOfWork.Repository<History>()
                .GetAllAsNoTracking(h => h.CaseNewsPaperId == newspaper.Id && h.Action != HistoryAction.Delete)
                .OrderByDescending(h => h.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);

            if (lastHistory == null)
                return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = false });

            // ── 3. Validate Withdraw Condition ───────────────────────────────────────
            // The logged in user must be the one who passed it (CreatedBy)
            // And it must still be assigned to the one they passed it to (ToTeamMemberId)
            if (lastHistory.CreatedBy != _loggedInUser)
                return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = false });
            
            if (newspaper.CaseTeamMemberId != lastHistory.ToTeamMemberId&&newspaper.IsFinished==false)
                return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = false });

            // ── 4. Authorize: Check if the logged-in user is an active team member ─────
            var expression = _loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request._request.CaseId);
           
            var currentUserMember = await teamMemberRepo
                .GetAllAsTracking(expression)
                .OrderByDescending(x => x.Index)
                .FirstOrDefaultAsync(cancellationToken);

            if (currentUserMember == null)
                return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = false });


            return Result.Success(new IsAuthorizeToWithdrawParperResponse { IsAuthorized = true });

        }
    }
}
