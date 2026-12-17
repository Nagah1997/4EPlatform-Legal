using _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.Validation;
using _4EPlatform.Application.Resources;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.GetLawsuitTypeById;

public class GetLawsuitTypeByIdQueryHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<GetLawsuitTypeByIdQuery, Result<GetLawsuitTypeByIdResponse>>
{
    /// <summary>
    /// Handles retrieving a single lawsuit type by its unique identifier.
    /// Handles the GetLawsuitTypeByIdQuery by validating and retrieving the lawsuit type.
    /// </summary>
    public async Task<Result<GetLawsuitTypeByIdResponse>> Handle(GetLawsuitTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var validator = new GetLawsuitTypeByIdValidator(_sharedLocalizer);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var lawsuitType = await _unitOfWork.Repository<LawsuitType>()
            .GetAllNoTracking()
            .Select(x => new GetLawsuitTypeByIdResponse
            {
                DTO = new GetLawsuitTypeByIdDTO
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    IsSeed = x.IsSeed
                }
            })
            .FirstOrDefaultAsync(x => x.DTO.Id == request.Request.Id, cancellationToken);

        if (lawsuitType == null)
            return Result<GetLawsuitTypeByIdResponse>.NotFound(_sharedLocalizer["NotFound"]);

        return Result<GetLawsuitTypeByIdResponse>.Success(lawsuitType, _sharedLocalizer["RetrievedSuccessfully"]);
    }
}