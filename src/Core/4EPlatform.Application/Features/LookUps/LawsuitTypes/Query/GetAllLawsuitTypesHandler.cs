using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.Pagination;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;

public class GetAllLawsuitTypesHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<GetAllLawsuitTypesQuery, Result<GetAllLawsuitTypeResponse>>
{
    private ResponsePagination _ResponsePagination = new();
    /// <summary>
    /// Handles retrieving a paginated list of LawsuitType entities with optional search filtering.
    ///
    /// Steps:
    /// 1. Fetches LawsuitType records using pagination parameters (PageNumber, PageSize).
    /// 2. Applies optional search filter on NameAr or NameEn if SearchTerm is provided.
    /// 3. Retrieves the LastUpdated date from the max UpdatedOn across all filtered records.
    /// 4. Maps each entity to GetAllLawsuitTypeResponseDTO using projection.
    /// 5. Returns NotFound if no records are found.
    /// 6. Prepares the response including pagination metadata and LastUpdated.
    /// 7. Returns a successful result with the retrieved list and pagination details.
    /// </summary>
    /// <param name="request">Contains pagination parameters (PageNumber, PageSize) and optional SearchTerm.</param>
    /// <param name="cancellationToken">.</param>
    /// <returns>A paginated result containing the list of LawsuitTypes and the LastUpdated date.</returns>
    public async Task<Result<GetAllLawsuitTypeResponse>> Handle(GetAllLawsuitTypesQuery request, CancellationToken cancellationToken)
    {
        var query = _unitOfWork.Repository<LawsuitType>()
            .GetAllAsNoTracking(
                request.RequestDto.PageNumber,
                request.RequestDto.PageSize,
                ref _ResponsePagination
            );

        if (!string.IsNullOrWhiteSpace(request.RequestDto.SearchTerm))
        {
            query = query.Where(x =>
                x.NameAr.Contains(request.RequestDto.SearchTerm) ||
                x.NameEn.Contains(request.RequestDto.SearchTerm));
        }

        var lastUpdated = await query.MaxAsync(x => x.UpdatedOn, cancellationToken);

        var list = await query.Select(x => new GetAllLawsuitTypeResponseDTO
        {
            Id = x.Id,
            NameAr = x.NameAr,
            NameEn = x.NameEn,
            IsSeed = x.IsSeed,
            CreateOn = x.CreatedOn,
            UpdatedOn = x.UpdatedOn
        }).ToListAsync(cancellationToken);

        if (!list.Any())
            return Result<GetAllLawsuitTypeResponse>.Error(_sharedLocalizer["NotFound"]);

        var response = new GetAllLawsuitTypeResponse
        {
            PageSize = _ResponsePagination.PageSize,
            PageIndex = _ResponsePagination.PageIndex,
            TotalPages = _ResponsePagination.TotalPages,
            TotalItems = _ResponsePagination.TotalItems,
            LastUpdated = lastUpdated,
            dto = list
        };

        return Result<GetAllLawsuitTypeResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
    }
}