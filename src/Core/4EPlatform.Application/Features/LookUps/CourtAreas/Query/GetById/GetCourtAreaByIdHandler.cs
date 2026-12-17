using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetById
{
    public class GetCourtAreaByIdHandler : IRequestHandler<GetCourtAreaByIdQuery, Result<GetCourtAreaByIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetCourtAreaByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves a specific court area by its unique identifier.
        /// </summary>
        public async Task<Result<GetCourtAreaByIdResponse>> Handle(GetCourtAreaByIdQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<CourtArea>()
                .GetAllAsNoTracking(x => x.Id == request.Id

                ).Select(x => new GetCourtAreaByIdDTO()
                {
                    LKCourtTypeId = x.LKCourtTypeId,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreatedOn = x.CreatedOn
                })
                .FirstOrDefaultAsync(cancellationToken);


            if (list == null)
            {
                return Result<GetCourtAreaByIdResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetCourtAreaByIdResponse
            {

                dto = list

            };

            return Result<GetCourtAreaByIdResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }
}



