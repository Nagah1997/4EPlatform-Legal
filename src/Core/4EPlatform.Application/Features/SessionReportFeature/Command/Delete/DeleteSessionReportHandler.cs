using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.Delete
{
    /// <summary>
    /// Handler for processing <see cref="DeleteSessionReportCommand"/> to soft delete a session report entry.
    /// </summary>
    public class DeleteSessionReportHandler : IRequestHandler<DeleteSessionReportCommand, Result<DeleteSessionReportResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> shareLocalizer;
        private readonly Guid _loggedInUser;
        private readonly ILoginUserValidation loginUserValidation;

        public DeleteSessionReportHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer,
             ILoginUserValidation loginUserValidation, IHttpContextAccessor _httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.shareLocalizer = shareLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            this.loginUserValidation = loginUserValidation;
        }

        public async Task<Result<DeleteSessionReportResponse>> Handle(DeleteSessionReportCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Deletes a specific session report by marking it as deleted.
            /// The session report can only be deleted if its related case stage
            /// and session are not currently in progress.
            /// </summary>
            /// <param name="request">
            /// The command containing the identifier of the session report to be deleted.
            /// </param>
            /// <param name="cancellationToken">
            /// A token used to cancel the operation if requested.
            /// </param>
            /// <returns>
            /// A result indicating whether the session report was successfully deleted.
            /// </returns>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the specified session report does not exist.
            /// </exception>
            /// <exception cref="InvalidOperationException">
            /// Thrown if the session report cannot be deleted because the related
            /// case stage or session is still in progress.
            /// </exception>
            /// 

            var sessionReport = unitOfWork.Repository<SessionReport>()
                .GetAllAsTracking(x => x.Id == request.Request.SessionReportId)
                .FirstOrDefault();

            if (sessionReport == null) {
                return Result<DeleteSessionReportResponse>.NotFound(shareLocalizer["SessionReportNotFound"]);
            }
            if (sessionReport.CaseStageSession.CaseStage.CaseStageStatus == CaseStageStatus.Inprogress || sessionReport.CaseStageSession.sessionStatus == SessionStatus.InProgress)
            {
                return Result<DeleteSessionReportResponse>.Error(shareLocalizer["YouCannotDeleteSessionReportBecauseCaseStageSessionIsInProgress"]);
            }

            sessionReport.State = State.Deleted;
            await unitOfWork.Repository<SessionReport>().UpdateAsync(sessionReport);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result<DeleteSessionReportResponse>.Success(new DeleteSessionReportResponse(), shareLocalizer["CaseStageIsDeletedSuccessfully"]);
        }
    }
}

