using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.DeleteCaseSatge
{
    public class DeleteCaseStageHandler : IRequestHandler<DeleteCaseStageCommand, Result<DeleteCaseStageResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> shareLocalizer;
        private readonly Guid _loggedInUser;
        private readonly ILoginUserValidation loginUserValidation;

        public DeleteCaseStageHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer,
             ILoginUserValidation loginUserValidation, IHttpContextAccessor _httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.shareLocalizer = shareLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            this.loginUserValidation = loginUserValidation;
        }
        /// <summary>
        /// Handles the deletion of a case stage (Soft Delete) with workflow consistency.
        /// Validates the request to ensure:
        /// - The case stage exists
        /// - The user has the required permissions
        /// - The reason for deletion is provided
        /// - The case stage is currently in "Inprogress" status
        /// 
        /// If validation passes:
        /// - The case stage is soft deleted by setting its State to 'Deleted'
        /// - If the stage has a parent (ParentCaseStageId), the parent stage is updated:
        ///     - CaseStageStatus is set to 'Inprogress'
        ///     - FinishedDate is reset to null
        /// 
        /// This ensures proper rollback in the case stage workflow.
        /// </summary>
        /// <param name="request">The command containing the CaseStageId and Reason for deletion.</param>
        /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
        /// <returns>
        /// A Result containing DeleteCaseStageResponse on success,
        /// or validation errors if the operation fails.
        /// </returns>
        public async Task<Result<DeleteCaseStageResponse>> Handle(DeleteCaseStageCommand request, CancellationToken cancellationToken)
        {
            var validator = new DeleteCaseStageValidation(unitOfWork, shareLocalizer, loginUserValidation);
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<DeleteCaseStageResponse>.Error(new ErrorList(errors));
            }

            var caseStage = unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseStageId)
                .FirstOrDefault();

            caseStage.State = State.Deleted;
            await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(caseStage);

            var perentCaseStage = unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                   .GetAllAsTracking(x => x.Id == caseStage.ParentCaseStageId)
                   .FirstOrDefault();

            if (perentCaseStage != null)
            {
                perentCaseStage.CaseStageStatus = CaseStageStatus.Inprogress;
                perentCaseStage.FinishedDate = null;
                await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(perentCaseStage); 
            }

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result<DeleteCaseStageResponse>.Success(new DeleteCaseStageResponse(), shareLocalizer["CaseStageIsDeletedSuccessfully"]);
        }
    }
}

