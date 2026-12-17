using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatForm.Infrastrucure.Pagination;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using MediatR;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Litigants.GetLitigants.Query
{
    public class GetLitigantsHandler
        : IRequestHandler<GetLitigantsQuery, Result<GetLitigantsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        public ResponsePagination _ResponsePagination;

        public GetLitigantsHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _lookUpsServiceProto = lookUpsServiceProto;
        }

        /// <summary>
        /// Retrieves a paginated list of litigants filtered by the provided search criteria.
        /// </summary>
        public async Task<Result<GetLitigantsResponse>> Handle(GetLitigantsQuery request, CancellationToken cancellationToken)
        {
            var identityTypesResponse = await _lookUpsServiceProto.GetAllIdentityTypeAsync(new RequestedLookUpAll());
            var identityTypesDict = identityTypesResponse.LookUpData
                .Where(x => Guid.TryParse(x.Id, out _))
                .ToDictionary(x => Guid.Parse(x.Id).ToString(), x => x.NameAr);

            var litigantsList = _unitOfWork.Repository<Litigant>()
                .GetAllAsNoTracking(
                    x => true,
                    request.Request.PageNumber,
                    request.Request.PageSize,
                    ref _ResponsePagination)
                .Select(x => new LitigantItemDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    PhoneNumber = x.PhoneNumber,
                    IdentityNumber = x.IdentityNumber,
                    LKIdentityTypeId = x.LKIdentityTypeId,
                }).ToList();

            litigantsList.ForEach(x =>
            {
                x.IdentityTypeName = x.LKIdentityTypeId.HasValue
                    ? identityTypesDict.GetValueOrDefault(x.LKIdentityTypeId.Value.ToString())
                    : null;
            });

            if (!litigantsList.Any())
                return Result<GetLitigantsResponse>.Success(new GetLitigantsResponse(), _sharedLocalizer["RetrievedSuccessfully"]);

            var response = new GetLitigantsResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Litigants = litigantsList
            };

            return Result<GetLitigantsResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
