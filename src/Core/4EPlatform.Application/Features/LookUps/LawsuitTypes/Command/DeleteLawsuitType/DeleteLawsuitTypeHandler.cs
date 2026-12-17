using _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.Validation;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.DeleteLawsuitType;
public class DeleteLawsuitTypeHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<DeleteLawsuitTypeCommand, Result<DeleteLawsuitTypeResponse>>
{
    /// <summary>
    /// Handles the deletion of a lawsuit type by ID.
    /// Prevents deletion of seeded (system) records where IsSeed is true.
    /// Handles the DeleteLawsuitTypeCommand by validating and deleting the lawsuit type.
    /// </summary>
    public async Task<Result<DeleteLawsuitTypeResponse>> Handle(DeleteLawsuitTypeCommand request, CancellationToken cancellationToken)
    {
        var validator = new DeleteLawsuitTypeValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var lawsuitType = await _unitOfWork.Repository<LawsuitType>()
            .GetByIdAsync(request.Request.Id);

        if (lawsuitType is null)
            return Result<DeleteLawsuitTypeResponse>.NotFound(_sharedLocalizer["NotFound"]);

        if (lawsuitType.Cases.Any())
            return Result<DeleteLawsuitTypeResponse>.NotFound(_sharedLocalizer["UCan`tDeletelawsuitTypeHasCases"]);

        lawsuitType.State = State.Deleted;
        _unitOfWork.Repository<LawsuitType>().UpdateAsync(lawsuitType);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();

        return Result<DeleteLawsuitTypeResponse>.Success(
            new DeleteLawsuitTypeResponse { Id = request.Request.Id },
            _sharedLocalizer["DeletedSuccessfully"]);
    }
}