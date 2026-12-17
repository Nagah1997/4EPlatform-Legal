using _4EPlatform.Application.Features.ArchiveNewsPaper.Command;

namespace _4EPlatform.Application.Features.ArchiveNewsPaperTest.Command
{
    public class ArchiveCaseTestHandler : IRequestHandler<ArchiveCaseTestCommand, Result<ArchiveCaseTestResponse>>

    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public ArchiveCaseTestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles archiving a case for test purposes by updating its status to Archived.
        /// </summary>
        public async Task<Result<ArchiveCaseTestResponse>> Handle(ArchiveCaseTestCommand request, CancellationToken cancellationToken)
        {
            var Case = _unitOfWork.Repository<Case>().GetAllAsTracking(a => a.Id == request.Request.Id).FirstOrDefault();
            Case.CaseStatus = CaseStatus.Archived;

            await _unitOfWork.Repository<Case>().UpdateAsync(Case);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<ArchiveCaseTestResponse>.Success(new ArchiveCaseTestResponse(), _sharedLocalizer["UpdateSuccessfully"]);

        }
    }
}
