using _4EPlatform.Application.Features.LookUps.Courts.Query;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

public class GetCourtsByLKCaseDirectionIdHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<GetCourtsByLKCaseDirectionIdQuery, Result<List<GetCourtByLKCaseDirectionIdResponse>>>
{
    /// <summary>
    /// Retrieves all courts filtered by a specific case direction lookup ID.
    /// </summary>
    public async Task<Result<List<GetCourtByLKCaseDirectionIdResponse>>> Handle(GetCourtsByLKCaseDirectionIdQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<_4EPlatform.Domain.Models.LookUps.CourtType>()
.GetAllNoTracking()
            .Where(x => x.LKCaseDirectionId == request.CaseDirectionId )
            .Select(x => new GetCourtByLKCaseDirectionIdResponse
            {
                Id = x.Id,
                NameAr = x.NameAr,
                NameEn = x.NameEn
            }).ToListAsync();

        return Result<List<GetCourtByLKCaseDirectionIdResponse>>.Success(list, _sharedLocalizer["RetrievedSuccessfully"]);
    }
}
