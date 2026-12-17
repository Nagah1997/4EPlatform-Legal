using _4EPlatform.Application.Features.Settings.CaseDirections.Commands.Validation;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.DeleteCaseDirection;

public class DeleteCaseDirectionCommandHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer)
    : IRequestHandler<DeleteCaseDirectionCommand, Result<DeleteCaseDirectionResponse>>
{
    /// <summary>
    /// Handles deleting a case direction by ID.
    /// Prevents deletion of system seed records (IsSeed = true).
    /// </summary>
    public async Task<Result<DeleteCaseDirectionResponse>> Handle(
        DeleteCaseDirectionCommand request,
        CancellationToken cancellationToken)
    {
        var validator = new DeleteCaseDirectionValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var caseDirection = _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>()
            .GetAllAsNoTracking(x => x.Id == request.Request.Id)
            .FirstOrDefault();

        if (caseDirection is null)
            return Result<DeleteCaseDirectionResponse>.NotFound(_sharedLocalizer["NotFound"]);
        if (caseDirection.LKCourtTypes.Any())
            return Result<DeleteCaseDirectionResponse>.Forbidden(_sharedLocalizer["UCan`tDeleteCaseDirectionHasCourtTypies"]);

        caseDirection.State = State.Deleted; // أو = 1
        _unitOfWork.Repository<Domain.Models.LookUps.CaseDirection>().UpdateAsync(caseDirection);
        await _unitOfWork.SaveChangesAsync();
        await _unitOfWork.CommitAsync();
        return Result<DeleteCaseDirectionResponse>.Success(
            new DeleteCaseDirectionResponse { Id = request.Request.Id },
            _sharedLocalizer["DeletedSuccessfully"]);
    }
}