using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetById
{
    /// <summary>
    /// Handler for processing <see cref="GetCourtTypeByIdQuery"/> to fetch court type details by id.
    /// </summary>
    public class GetCourtTypeByIdHandler : IRequestHandler<GetCourtTypeByIdQuery, Result<GetCourtTypeByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetCourtTypeByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        public async Task<Result<GetCourtTypeByIdResponse>> Handle(GetCourtTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<CourtType>()
                .GetAllAsNoTracking(x => x.Id == request.Id,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetCourtTypeByIdDTO()
                {
                    LKCaseDirectionId = x.LKCaseDirectionId,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreatedOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetCourtTypeByIdResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetCourtTypeByIdResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetCourtTypeByIdResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }

}

