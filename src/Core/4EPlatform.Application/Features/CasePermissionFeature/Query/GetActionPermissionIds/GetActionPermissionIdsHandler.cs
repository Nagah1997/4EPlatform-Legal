using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CasePermissions.Query.GetActionPermissionIds
{
    public class GetActionPermissionIdsHandler : IRequestHandler<GetActionPermissionIdsQuery, Result<GetActionPermissionIdsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetActionPermissionIdsHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Handles the retrieval of action permission IDs associated with a specific case and case team member.
        /// </summary>
        /// <remarks>
        /// This method fetches paginated CasePermission records filtered by CaseId and CaseTeamMemberId,
        /// and maps them to GetActionPermissionIdsDTO objects. If no records are found, the method
        /// returns a NotFound result.
        /// </remarks>
        /// <param name="request">
        /// The query object containing the CaseId, CaseTeamMemberId, page number, and page size used
        /// to filter and paginate the action permission records.
        /// </param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>
        /// A result containing paginated action permission IDs mapped to DTOs. Returns NotFound if no records exist.
        /// </returns>

        public async Task<Result<GetActionPermissionIdsResponse>> Handle(GetActionPermissionIdsQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<CasePermission>()
                .GetAllAsNoTracking(x => x.CaseId == request.Request.CaseId && x.CaseTeamMember.UserId == request.Request.CaseTeamMemberId,
                request.Request.PageNumber,
                request.Request.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetActionPermissionIdsDTO()
                {
                    ActionPermissionId = x.ActionPermissionId,

                    CreatedOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetActionPermissionIdsResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetActionPermissionIdsResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                ActionPermissionIds = list

            };

            return Result<GetActionPermissionIdsResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}
