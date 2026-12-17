using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;

public class UpdateLawsuitTypeHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<UpdateLawsuitTypeCommand, Result<UpdateLawsuitTypeResponse>>
{
    /// <summary>
    /// Handles updating an existing lawsuit type.
    /// Handles the UpdateLawsuitTypeCommand by validating and updating the lawsuit type.
    /// </summary>
    public async Task<Result<UpdateLawsuitTypeResponse>> Handle(UpdateLawsuitTypeCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateLawsuitTypeValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var lawsuitType = await _unitOfWork.Repository<LawsuitType>()
            .GetByIdAsync(request.Request.Id);

        if (lawsuitType is null)
            return Result<UpdateLawsuitTypeResponse>.NotFound(_sharedLocalizer["NotFound"]);

        lawsuitType.NameAr = request.Request.NameAr;
        lawsuitType.NameEn = request.Request.NameEn;

        _unitOfWork.Repository<LawsuitType>().UpdateAsync(lawsuitType);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        var response = new UpdateLawsuitTypeResponse
        {
            DTO = new UpdateLawsuitTypeDTO
            {
                Id = lawsuitType.Id,
                NameAr = lawsuitType.NameAr,
                NameEn = lawsuitType.NameEn
            }
        };

        return Result<UpdateLawsuitTypeResponse>.Success(response, _sharedLocalizer["UpdatedSuccessfully"]);
    }
}