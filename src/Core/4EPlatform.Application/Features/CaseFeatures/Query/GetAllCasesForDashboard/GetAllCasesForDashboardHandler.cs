using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllCasesForDashboard
{
    /// <summary>
    /// Retrieves paginated unfinished cases for the dashboard based on the logged-in user's team membership.
    /// </summary>
    public class GetAllCasesForDashboardHandler(
        IUnitOfWork _unitOfWork,
        IStringLocalizer<SharedResource> _sharedLocalizer,
        IHttpContextAccessor _httpContextAccessor)
        : IRequestHandler<GetAllCasesForDashboardQuery, Result<GetAllCasesForDashboardResponse>>
    {
        private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        private ResponsePagination _responsePagination = new();

        public async Task<Result<GetAllCasesForDashboardResponse>> Handle(GetAllCasesForDashboardQuery request, CancellationToken cancellationToken)
        {
            var cases = await _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(
                    x => !x.IsFinished &&
                         x.CaseTeamMembers.Any(tm => tm.UserId == _loggedInUser),
                    request.Request.PageNumber,
                    request.Request.PageSize,
                    ref _responsePagination)
                .Select(x => new GetAllCasesForDashboardDto
                {
                    Id = x.Id,
                    Name = x.CaseName,
                    Code = x.Code
                })
                .ToListAsync(cancellationToken);

            if (!cases.Any())
            {
                return Result<GetAllCasesForDashboardResponse>.Success(new GetAllCasesForDashboardResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
            }

            var response = new GetAllCasesForDashboardResponse
            {
                Cases = cases,
                PageSize = _responsePagination.PageSize,
                PageIndex = _responsePagination.PageIndex,
                TotalPages = _responsePagination.TotalPages,
                TotalItems = _responsePagination.TotalItems
            };

            return Result<GetAllCasesForDashboardResponse>.Success(
                response,
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
