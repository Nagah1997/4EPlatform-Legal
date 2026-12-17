using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Delete
{
    /// <summary>
    /// Handler for processing <see cref="DeleteCourtTypeCommand"/> to soft delete a court type lookup entry.
    /// </summary>
    public class DeleteCourtTypeHandler : IRequestHandler<DeleteCourtTypeCommand, Result<DeleteCourtTypeResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteCourtTypeHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        public async Task<Result<DeleteCourtTypeResponse>> Handle(DeleteCourtTypeCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Handles the deletion of a CourtType entity.
            /// </summary>
            /// <remarks>
            /// This method retrieves the CourtType by its Id, validates its existence,
            /// and ensures it is not a seeded (system-defined) record.
            /// If valid, it marks the entity as deleted, updates it in the database,
            /// and commits the transaction.
            /// Returns an error result if the entity is not found or cannot be deleted.
            /// </remarks>
            /// <param name="request">The command containing the Id of the CourtType to delete.</param>
            /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
            /// <returns>A result indicating success or failure of the delete operation.</returns>
            var entity = _unitOfWork.Repository<CourtType>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteCourtTypeResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteCourtTypeResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }

            if (entity.Cases.Any() || entity.CourtAreas.Any())
                return Result<DeleteCourtTypeResponse>.Forbidden(_sharedLocalizer["UCan`tDeleteCourtHasCasesAndCourtAreas"]);

            entity.State = State.Deleted;
            await _unitOfWork.Repository<CourtType>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteCourtTypeResponse>.Success(
                    new DeleteCourtTypeResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }

}

