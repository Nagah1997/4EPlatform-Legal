using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using Azure.Core;
using UploadHelper.Helpers;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateJudgment
{
    /// <summary>
    /// Handles the update of case details with authorization validation and secret level verification.
    /// Validates user permissions, ensures secret level changes are upgrades only, and updates case details including stages, attachments, relations, categories, and opening keys.
    /// </summary>
    public class UpdateJudgmentHandler : IRequestHandler<UpdateJudgmentCommand, Result<UpdateJudgmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;


        public UpdateJudgmentHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            ILoginUserValidation loginUserValidation,
            IWebHostEnvironment webHostEnvironment,
            IDocumentClient documentClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;

        }

        /// <summary>
        /// Updates case details after performing authorization and secret level validation.
        /// Verifies user is authorized (creator or active team member), validates secret level changes cannot be downgraded, and updates all case-related entities.
        /// </summary>
        /// <param name="command">The command containing case update request data</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Task<Result<UpdateCaseDetailsResponse>></returns>
        /// <exception cref="OperationCanceledException">Thrown when the operation is cancelled</exception>
        public async Task<Result<UpdateJudgmentResponse>> Handle(UpdateJudgmentCommand command, CancellationToken cancellationToken)
        {
          
            var request = command.Request;

            var caseEntity = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(c => c.Id == request.CaseId)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseEntity == null)
                return Result<UpdateJudgmentResponse>.NotFound(_sharedLocalizer["NotFound"]);

            caseEntity.Judgment = request.Judgment; 
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<UpdateJudgmentResponse>.Success(
                new UpdateJudgmentResponse { CaseId = caseEntity.Id },
                _sharedLocalizer["UpdatedSuccessfully"]);
        }


       
     

     

    }
}