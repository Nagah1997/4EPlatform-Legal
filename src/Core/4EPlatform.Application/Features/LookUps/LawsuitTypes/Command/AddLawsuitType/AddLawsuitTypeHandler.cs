using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;


public class AddLawsuitTypeHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<AddLawsuitTypeCommand, Result<AddLawsuitTypeResponse>>
{
    /// <summary>
    /// Handles the creation of a new lawsuit type.
    /// Handles the AddLawsuitTypeCommand by validating and persisting a new lawsuit type.
    /// </summary>
    public async Task<Result<AddLawsuitTypeResponse>> Handle(AddLawsuitTypeCommand request, CancellationToken cancellationToken)
    {
        var validator = new AddLawsuitTypeValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var lawsuitType = new LawsuitType
        {
            NameAr = request.Request.NameAr,
            NameEn = request.Request.NameEn,
            IsSeed = false
        };

        await _unitOfWork.Repository<LawsuitType>().AddAsync(lawsuitType);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        var response = new AddLawsuitTypeResponse
        {
            LawsuitTypeDTO = new AddLawsuitTypeResponseDTO
            {
                Id = lawsuitType.Id,
                NameAr = lawsuitType.NameAr,
                NameEn = lawsuitType.NameEn
            }
        };

        return Result<AddLawsuitTypeResponse>.Success(response, _sharedLocalizer["CreatedSuccessfully"]);
    }
}