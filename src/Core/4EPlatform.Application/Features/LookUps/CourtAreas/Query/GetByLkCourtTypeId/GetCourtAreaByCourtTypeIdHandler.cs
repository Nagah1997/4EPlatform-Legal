
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId
{
    /// <summary>
    /// Handler for processing <see cref="GetCourtAreaByCourtTypeIdQuery"/> to fetch court areas linked to a court type.
    /// </summary>
    public class GetCourtAreaByCourtTypeIdHandler : IRequestHandler<GetCourtAreaByCourtTypeIdQuery, Result<GetCourtAreaByCourtTypeIdResponse>>
    {
        
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;
        /// <summary>
        /// Retrieves a paginated list of Court Areas.
        /// The result should be filtered by Court Type and includes in LkCaseStatusController-->GetLkCaseStatusHandler.
        /// Arabic and English names along with creation details.
        /// </summary>
        public GetCourtAreaByCourtTypeIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        public async Task<Result<GetCourtAreaByCourtTypeIdResponse>> Handle(GetCourtAreaByCourtTypeIdQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<CourtArea>()
                .GetAllAsNoTracking(x => request.LKCourtTypeId == null || x.LKCourtTypeId == request.LKCourtTypeId,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetCourtAreaByCourtTypeIdDTO()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreatedOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetCourtAreaByCourtTypeIdResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetCourtAreaByCourtTypeIdResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetCourtAreaByCourtTypeIdResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}


