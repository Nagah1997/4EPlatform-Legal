

using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll
{
    /// <summary>
    /// Handler for processing <see cref="GetAllCourtTypeQuery"/> to fetch all court type lookup records.
    /// </summary>
    public class GetAllCourtTypeHandler : IRequestHandler<GetAllCourtTypeQuery, Result<GetAllCourtTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllCourtTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Handles retrieving a paginated list of CourtType entities.
        /// 
        /// Steps:
        /// 1. Fetches CourtType records using pagination parameters (PageNumber, PageSize).
        /// 2. Maps each entity to GetAllCourtTypeDto using projection.
        /// 3. Returns NotFound if no records are found.
        /// 4. Prepares the response including pagination metadata.
        /// 5. Returns a successful result with the retrieved list and pagination details.
        /// </summary>

        public async Task<Result<GetAllCourtTypeResponse>> Handle(GetAllCourtTypeQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<CourtType>()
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

            var list = await query.Select(x => new GetAllCourtTypeDto()
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn,
                IsSeed = x.IsSeed,
                LKCaseDirectionId = x.LKCaseDirectionId,
                CreateOn = x.CreatedOn,
                UpdatedOn = x.UpdatedOn 
            }).ToListAsync(cancellationToken);

            if (!list.Any())
            {
                return Result<GetAllCourtTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetAllCourtTypeResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                LastUpdated = lastUpdated, 
                dto = list
            };

            return Result<GetAllCourtTypeResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
    
    }

