


namespace _4EPlatform.Application.Features.CaseOpeningKey.Command.Delete
{
    public class DeleteCaseOpeningKeyHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<DeleteCaseOpeningKeyCommand, Result<DeleteCaseOpeningKeyResponse>>
    {
        /// <summary>
        /// Handles deleting Case Opening Keys for a specific case.
        /// Retrieves all matching CaseOpeningKey records based on CaseId and a list of OpeningKeyIds,
        /// marks them as deleted by updating their state,
        /// and saves the changes to the database.
        /// Returns an error if no matching records are found,
        /// otherwise returns a success result after deletion.
        /// </summary>
        public async Task<Result<DeleteCaseOpeningKeyResponse>> Handle(DeleteCaseOpeningKeyCommand request, CancellationToken cancellationToken)
        {
            var openingKeys = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseOpeningKey>()
                       .GetAllAsTracking(s => s.CaseId == request.Request.CaseId && request.Request.OpeningKeyIds.Contains(s.OpeningKeyId))
                       .ToListAsync();

            if (!openingKeys.Any())
            {
                return Result.Error(_sharedLocalizer["NotFound"]);
            }

            foreach (var openingKey in openingKeys)
            {
                openingKey.State = State.Deleted;
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(new DeleteCaseOpeningKeyResponse(), _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}
