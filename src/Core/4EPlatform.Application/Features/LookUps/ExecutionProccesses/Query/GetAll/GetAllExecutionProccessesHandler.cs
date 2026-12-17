
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;


namespace _4EPlatform.Application.Features.LookUps.ExecutionProccesses.Query.GetAll
{
    /// <summary>
    /// Handler for processing <see cref="GetAllExecutionProccessesQuery"/> to fetch execution process lookup records.
    /// </summary>
    public class GetAllExecutionProccessesHandler : IRequestHandler<GetAllExecutionProccessesQuery, Result<GetAllExecutionProccessesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _ResponsePagination;

        public GetAllExecutionProccessesHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
        }
        /// <summary>
        /// Retrieves a paginated list of case status lookup data.
        /// Returns ExecutionProccesses names in both Arabic and English along with creation information.
        /// </summary>

        public async Task<Result<GetAllExecutionProccessesResponse>> Handle(GetAllExecutionProccessesQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<ExecutionProccess>()
                .GetAllAsNoTracking(
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination
                ).Select(x => new GetAllExecutionProccessesDTO()
                {
                    Id = x.Id,
                    NameAr = x.NameAr?? "",
                    NameEn = x.NameEn??"",
                    IsSeed = x.IsSeed,
                    CreateOn = x.CreatedOn
                })
                .ToListAsync(cancellationToken);


            if (!list.Any())
            {
                return Result<GetAllExecutionProccessesResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }

            var response = new GetAllExecutionProccessesResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = list

            };

            return Result<GetAllExecutionProccessesResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }
    
    }
}
