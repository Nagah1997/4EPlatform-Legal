using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Delete
{
    public class DeleteCourtAreaHandler : IRequestHandler<DeleteCourtAreaCommand, Result<DeleteCourtAreaResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public DeleteCourtAreaHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Handles the deletion of a CourtArea entity.
        /// </summary>
        /// <remarks>
        /// This method retrieves the CourtArea by its Id, validates its existence,
        /// and ensures it is not a seeded (system-defined) record.
        /// If valid, it marks the entity as deleted, updates it in the database,
        /// and commits the transaction.
        /// Returns an error result if the entity is not found or cannot be deleted.
        /// </remarks>
        /// <param name="request">The command containing the Id of the CourtArea to delete.</param>
        /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
        /// <returns>A result indicating success or failure of the delete operation.</returns>

        public async Task<Result<DeleteCourtAreaResponse>> Handle(DeleteCourtAreaCommand request, CancellationToken cancellationToken)
        {
            var entity = _unitOfWork.Repository<CourtArea>().GetAllAsTracking(x => x.Id == request.Id).FirstOrDefault();

            if (entity == null)
            {
                return Result<DeleteCourtAreaResponse>.Error(
                _sharedLocalizer["NotFound"]);
            }
            if (entity.IsSeed)
            {
                return Result<DeleteCourtAreaResponse>.Error(
                _sharedLocalizer["CanNotDeleteAsItAddByAdmin"]);
            }



            entity.State = State.Deleted;
            await _unitOfWork.Repository<CourtArea>().UpdateAsync(entity);
            _unitOfWork.SaveChanges();
            _unitOfWork.Commit();
            return Result<DeleteCourtAreaResponse>.Success(
                    new DeleteCourtAreaResponse(),
                    _sharedLocalizer["DeletedSuccessfully"]);
        }



    }


}
