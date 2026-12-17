


using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseOpeningKey.Query.GetAll
{
    public class GetAllCaseOpeningKeyHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer , IOpeningKeyClient _openingKeyClient)
        : IRequestHandler<GetAllCaseOpeningKeyQuery, Result<GetAllCaseOpeningKeyResponse>>
    {
        /// <summary>
        /// Handles retrieving all Case Opening Keys for a specific case with pagination.
        /// Fetches CaseOpeningKey records based on CaseId,
        /// then retrieves detailed Opening Key data from the external OpeningKey service,
        /// maps the data into response DTOs,
        /// and returns the paginated result including total items and pages.
        /// </summary>
        public async Task<Result<GetAllCaseOpeningKeyResponse>> Handle(GetAllCaseOpeningKeyQuery request, CancellationToken cancellationToken)
        {
            var paggination = new ResponsePagination();

            var openingKeys = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseOpeningKey>()
                       .GetAllAsTracking(s => s.CaseId == request.Request.Id , request.Request.PageNumber , request.Request.PageSize , ref paggination)
                       .ToListAsync();
            var response = new GetAllCaseOpeningKeyResponse();
            if (openingKeys.Any())
            {
                var ids = openingKeys.Select(x=> x.OpeningKeyId.ToString()).ToList();
                var openingKeyData = await _openingKeyClient.GetOpeningKeysByIds(ids);

                var caseOpeningKeyDto = openingKeyData.Select(x=> new GetAllCaseOpeningKeyDto()
                {
                    FileId = Guid.TryParse(x.Id , out var fileId) ? fileId : Guid.Empty,
                    OpeningKeyFileName = x.Name,
                    OpeningKeys = x.OpeningKeys.Select(o=> new OpeningKey()
                    {
                        OpeningKeyId = Guid.TryParse(o.Id, out var id) ? id : Guid.Empty,
                        Name = o.Name,
                        ClassificationsType = o.ClassificationsType.Select(c=> (ClassificationsType) c).ToList()
                    }).ToList()

                }).ToList();

                response.CaseOpeningKeyDtos = caseOpeningKeyDto;
            }

            response.TotalItems = paggination.TotalItems;
            response.TotalPages = paggination.TotalPages;
            response.PageSize = paggination.PageSize;
            response.PageIndex = paggination.PageIndex;

            return Result<GetAllCaseOpeningKeyResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
