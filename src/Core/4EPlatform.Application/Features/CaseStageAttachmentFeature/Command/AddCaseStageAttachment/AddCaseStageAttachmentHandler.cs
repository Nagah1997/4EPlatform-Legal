using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.AddCaseStageAttachment
{
    /// <summary>
    /// Handles the command to add a new attachment to a Case Stage.
    /// If CaseStageSessionId is provided, the attachment will be linked to both the Stage and the Session.
    /// Files are uploaded and saved to the server before being linked.
    /// </summary>
    public class AddCaseStageAttachmentHandler : IRequestHandler<AddCaseStageAttachmentCommand, Result<AddCaseStageAttachmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoginUserValidation _loginUserValidation;
        private Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AddCaseStageAttachmentHandler(IUnitOfWork unitOfWork, ILoginUserValidation loginUserValidation, IStringLocalizer<SharedResource> shareLocalizer, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _loginUserValidation = loginUserValidation;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _shareLocalizer = shareLocalizer;
            _webHostEnvironment = webHostEnvironment;
        }
        /// <summary>
        /// Handles the addition of one or more attachments to a case stage as specified by the command request.
        /// </summary>
        /// <remarks>Validation is performed on the request before any attachments are added. If
        /// validation fails, the result contains error details and no attachments are added.</remarks>
        /// <param name="request">The command containing the details of the case stage and the attachments to be added. Cannot be null.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns> The task result contains a Result object with an AddCaseStageAttachmentResponse if the operation succeeds;
        /// otherwise, contains error information if validation fails or the operation cannot be completed.</returns>
        public async Task<Result<AddCaseStageAttachmentResponse>> Handle(AddCaseStageAttachmentCommand request, CancellationToken cancellationToken)
        {
            var validator = new AddCaseStageAttachmentValidation(_unitOfWork, _shareLocalizer, _loginUserValidation);
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<AddCaseStageAttachmentResponse>.Error(new ErrorList(errors));
            }

            var req = request.Request;

            if (!req.CaseStageSessionId.HasValue)
            {
                var hasSession = await _unitOfWork
                    .Repository<Domain.Models.SessionModels.CaseStageSession>()
                    .GetAllAsNoTracking(x => x.CaseStageId == req.CaseStageId)
                    .AnyAsync(cancellationToken);

                if (hasSession)
                {
                    return Result<AddCaseStageAttachmentResponse>.Error(
                        _shareLocalizer["CaseStageHasSessionsPleaseSelectASession"]);
                }
            }

            var caseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == req.CaseStageId)
                .Include(x => x.CaseStageAttachments)
                .FirstOrDefaultAsync(cancellationToken);

            var addedAttachmentIds = new List<Guid>();

            foreach (var file in req.Attachments)
            {
                var filePath = await Upload.UploadFileSmartAsync(file, _webHostEnvironment, $"Share/{Guid.NewGuid()}ShareAttachments");

                var entity = new CaseStageAttachment
                {
                    Name = file.FileName,
                    FileName = Upload.GetFileName(file.FileName),
                    FileUrl = filePath,
                    SourceType = req.SourceType,
                    LkAttachmentTypeId = req.LkAttachmentTypeId,
                    LkSecretLevelId = req.LkSecretLevelId,
                    Description = req.Description,
                    Note = req.Note,
                    CaseStageId = req.CaseStageId,
                    CaseStageSessionId = req.CaseStageSessionId, 
                };

                caseStage.CaseStageAttachments.Add(entity);
                await _unitOfWork.SaveChangesAsync();
                addedAttachmentIds.Add(entity.Id);
            }

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(caseStage);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var response = new AddCaseStageAttachmentResponse { AttachmentIds = addedAttachmentIds };
            return Result<AddCaseStageAttachmentResponse>.Success(response, _shareLocalizer["AddedSuccessfully"]);
        }
    }
}
