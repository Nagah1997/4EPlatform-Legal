namespace _4EPlatform.Application.Features.LookUps.RegulatoryDuration.Query.GetAll
{
    internal class GetAllRegulatoryDurationHandler : IRequestHandler<GetAllRegulatoryDurationQuery, Result<GetAllRegulatoryDurationResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllRegulatoryDurationHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves all regulatory duration  with filter RegulatoryDurationType enum value.
        /// </summary>
        public async Task<Result<GetAllRegulatoryDurationResponse>> Handle(GetAllRegulatoryDurationQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<_4EPlatform.Domain.Models.LookUps.RegulatoryDuration>()
                .GetAllAsNoTracking(x => request.requestdto.RegulatoryDurationType == null || x.regulatoryDurationType == request.requestdto.RegulatoryDurationType,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllRegulatoryDurationTypeDTO()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    NumberOfDays = x.NumberOfDays,
                    RegulatoryDurationType = x.regulatoryDurationType,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetAllRegulatoryDurationResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetAllRegulatoryDurationResponse()
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Data = list

            };

            return Result<GetAllRegulatoryDurationResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }

    }

}

