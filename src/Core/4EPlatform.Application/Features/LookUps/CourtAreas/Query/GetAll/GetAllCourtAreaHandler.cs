
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;


namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll
{
    internal class GetAllCourtAreaHandler : IRequestHandler<GetAllCourtAreaQuery, Result<GetAllCourtAreaResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllCourtAreaHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves all court areas lookup data.
        /// </summary>
        public async Task<Result<GetAllCourtAreaResponse>> Handle(GetAllCourtAreaQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<CourtArea>()
                .GetAllAsNoTracking(
                    request.requestdto.PageNumber,
                    request.requestdto.PageSize,
                    ref _ResponsePagination
                );

            if (!string.IsNullOrWhiteSpace(request.requestdto.SearchTerm))
            {
                query = query.Where(x =>
                    x.NameAr.Contains(request.requestdto.SearchTerm) ||
                    x.NameEn.Contains(request.requestdto.SearchTerm));
            }

            var lastUpdated = await query.MaxAsync(x => x.UpdatedOn, cancellationToken);
            var list = await query.Select(x => new GetAllCourtAreaDto()
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                IsSeed = x.IsSeed,
                LKCourtTypeId = x.LKCourtTypeId,
                CreateOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn
            })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetAllCourtAreaResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetAllCourtAreaResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                LastUpdated = lastUpdated,
                dto = list

            };

            return Result<GetAllCourtAreaResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }

}

