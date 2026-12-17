using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails
{
    /// <summary>
    /// Handles the update of case details with authorization validation and secret level verification.
    /// Validates user permissions, ensures secret level changes are upgrades only, and updates case details including stages, attachments, relations, categories, and opening keys.
    /// </summary>
    public class UpdateCaseDetailHandler : IRequestHandler<UpdateCaseDetailsCommand, Result<UpdateCaseDetailsResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUserId;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDocumentClient _documentClient;


        public UpdateCaseDetailHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            ILoginUserValidation loginUserValidation,
            IWebHostEnvironment webHostEnvironment,
            IDocumentClient documentClient)
        {
            _unitOfWork = unitOfWork;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
            _loginUserValidation = loginUserValidation;
            _webHostEnvironment = webHostEnvironment;
            _documentClient = documentClient;
        }

        /// <summary>
        /// Updates case details after performing authorization and secret level validation.
        /// Verifies user is authorized (creator or active team member), validates secret level changes cannot be downgraded, and updates all case-related entities.
        /// </summary>
        /// <param name="command">The command containing case update request data</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Task<Result<UpdateCaseDetailsResponse>></returns>
        /// <exception cref="OperationCanceledException">Thrown when the operation is cancelled</exception>
        public async Task<Result<UpdateCaseDetailsResponse>> Handle(UpdateCaseDetailsCommand command, CancellationToken cancellationToken)
        {
            var validator = new UpdateCaseDetailsCommandValidator(_sharedLocalizer);
            var validate = validator.Validate(command);
            if (!validate.IsValid)
                return Result.Error(new ErrorList(validate.Errors.Select(e => e.ErrorMessage).ToList()));

            var request = command.Request;

            var caseEntity = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(c => c.Id == request.CaseId)
                .Include(c => c.CaseTeamMembers)
                .Include(c => c.CaseStages)
                .ThenInclude(s => s.CaseStageAttachments)
                .Include(c => c.LawsuitRequests)
                .Include(c => c.AttachmentCases)
                .Include(c => c.CaseRelations)
                .Include(c => c.CaseCategories)
                .Include(c => c.CaseOpeningKeys)
                .FirstOrDefaultAsync(cancellationToken);

            if (caseEntity == null)
                return Result<UpdateCaseDetailsResponse>.NotFound(_sharedLocalizer["NotFound"]);

            if (!IsUserAuthorized(caseEntity))
                return Result<UpdateCaseDetailsResponse>.Forbidden(_sharedLocalizer["Unauthorized"]);

            // Validate lookup IDs existence
            var lookupValidation = await ValidateLookupIds(request);
            if (!lookupValidation.IsValid)
                return Result<UpdateCaseDetailsResponse>.Error(lookupValidation.ErrorMessage);

            var needsSecretLevelValidation =
            (request.LKSecertLevelId.HasValue && request.LKSecertLevelId != caseEntity.LKSecertLevelId) ||
            (request.AttachmentCases != null && request.AttachmentCases.Any(a => a.Id.HasValue && a.LkSecretLevelId.HasValue));

            if (needsSecretLevelValidation)
            {
                var secretLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync(new RequestedLookUpAll { });

                if (request.LKSecertLevelId.HasValue && request.LKSecertLevelId != caseEntity.LKSecertLevelId)
                {
                    var validation = ValidateSecretLevelChange(
                        secretLevelList.LookUpData,
                        caseEntity.LKSecertLevelId,
                        request.LKSecertLevelId.Value);

                    if (!validation.IsValid)
                        return Result<UpdateCaseDetailsResponse>.Error(validation.ErrorMessage);
                }

                if (request.AttachmentCases != null && request.AttachmentCases.Any())
                {
                    var attachmentValidation = ValidateAttachmentSecretLevelChanges(
                        secretLevelList.LookUpData,
                        caseEntity.AttachmentCases,
                        request.AttachmentCases);

                    if (!attachmentValidation.IsValid)
                        return Result<UpdateCaseDetailsResponse>.Error(attachmentValidation.ErrorMessage);
                }
            }

            var updateResult = await UpdateCaseDetails(caseEntity, request);
            if (!updateResult.IsValid)
                return Result<UpdateCaseDetailsResponse>.Error(updateResult.ErrorMessage);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<UpdateCaseDetailsResponse>.Success(
                new UpdateCaseDetailsResponse { CaseId = caseEntity.Id },
                _sharedLocalizer["UpdatedSuccessfully"]);
        }


        /// <summary>
        /// Validates that the secret level change is an upgrade and not a downgrade.
        /// Compares the index values of current and new secret levels.
        /// </summary>
        /// <param name="lookUpData">Collection of secret level lookup data</param>
        /// <param name="currentSecretLevelId">Current secret level identifier</param>
        /// <param name="newSecretLevelId">New secret level identifier</param>
        /// <returns>Tuple indicating validation result and error message if invalid</returns>
        /// <summary>
        /// Validates that the secret level change is an upgrade and not a downgrade.
        /// Compares the index values of current and new secret levels.
        /// </summary>
        /// <param name="lookUpData">Collection of secret level lookup data</param>
        /// <param name="currentSecretLevelId">Current secret level identifier</param>
        /// <param name="newSecretLevelId">New secret level identifier</param>
        /// <returns>Tuple indicating validation result and error message if invalid</returns>
        private (bool IsValid, string ErrorMessage) ValidateSecretLevelChange(
              IEnumerable<dynamic> lookUpData, Guid? currentSecretLevelId, Guid newSecretLevelId)
        {
            var currentSecretLevel = currentSecretLevelId.HasValue
        ? lookUpData.FirstOrDefault(x => x.Id == currentSecretLevelId.Value.ToString())
        : null;

            var newSecretLevel = lookUpData
                .FirstOrDefault(x => x.Id == newSecretLevelId.ToString());

            if (newSecretLevel == null)
                return (false, _sharedLocalizer["InvalidSecretLevel"]);

            if (currentSecretLevel == null)
                return (true, string.Empty);

            if (newSecretLevel.Index < currentSecretLevel.Index)
                return (false, _sharedLocalizer["SecretLevelCannotBeDowngraded"]);

            return (true, string.Empty);
        }

        /// <summary>
        /// Validates secret level changes for multiple attachment cases.
        /// Ensures no attachment secret level is downgraded during the update.
        /// </summary>
        /// <param name="lookUpData">Collection of secret level lookup data</param>
        /// <param name="existingAttachments">Existing attachment cases collection</param>
        /// <param name="attachmentRequests">List of attachment update requests</param>
        /// <returns>Tuple indicating validation result and error message if invalid</returns>
        private (bool IsValid, string ErrorMessage) ValidateAttachmentSecretLevelChanges(
            IEnumerable<dynamic> lookUpData,
            ICollection<AttachmentCase> existingAttachments,
            List<UpdateAttachmentCaseRequest> attachmentRequests)
        {
            foreach (var attachmentRequest in attachmentRequests.Where(r => r.Id.HasValue && r.LkSecretLevelId.HasValue))
            {
                var existingAttachment = existingAttachments
                    .FirstOrDefault(a => a.Id == attachmentRequest.Id!.Value);

                if (existingAttachment == null || existingAttachment.LkSecretLevelId == attachmentRequest.LkSecretLevelId)
                    continue;

                var validation = ValidateSecretLevelChange(
                    lookUpData,
                    existingAttachment.LkSecretLevelId,
                    attachmentRequest.LkSecretLevelId!.Value);

                if (!validation.IsValid)
                    return (false, _sharedLocalizer["SecretLevelCannotBeDowngraded"]);
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Checks if the logged-in user is authorized to update the case.
        /// User is authorized if they are the case creator or an active main team member.
        /// </summary>
        /// <param name="caseEntity">The case entity to check authorization for</param>
        /// <returns>True if user is authorized, false otherwise</returns>
        private bool IsUserAuthorized(Case caseEntity)
        {
            if (caseEntity.CreatedBy == _loggedInUserId)
                return true;

            return caseEntity.CaseTeamMembers.Any(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActiveAndInProgress(caseEntity.Id).Compile());

        }

        /// <summary>
        /// Updates the case entity with request data including stages, lawsuit requests, attachments, relations, categories, and opening keys.
        /// </summary>
        /// <param name="caseEntity">The case entity to update</param>
        /// <param name="request">The update request containing new values</param>
        private async Task<(bool IsValid, string ErrorMessage)> UpdateCaseDetails(Case caseEntity, UpdateCaseDetailsRequest request)
        {
            caseEntity.SummaryOfTheLawsuit = request.SummaryOfTheLawsuit ?? caseEntity.SummaryOfTheLawsuit;
            caseEntity.LawsuitDescription = request.LawsuitDescription ?? caseEntity.LawsuitDescription;
            caseEntity.Attribution = request.Attribution ?? caseEntity.Attribution;
            caseEntity.Judgment = request.Judgment;
            caseEntity.Code = request.Code;
            if (request.LKSecertLevelId.HasValue)
                caseEntity.LKSecertLevelId = request.LKSecertLevelId;

            if (request.LKLawsuitTypeId.HasValue)
                caseEntity.LKLawsuitTypeId = request.LKLawsuitTypeId;

            if (request.LKCourtId.HasValue)
                caseEntity.LKCourtTypeId = request.LKCourtId;

            if (request.LawsuitDate != default)
                caseEntity.LawsuitDate = request.LawsuitDate;

            await UpdateCaseStage(caseEntity, request);

            if (request.LawsuitRequests != null)
                UpdateLawsuitRequests(caseEntity, request.LawsuitRequests);

            if (request.DeletedAttachmentIds != null && request.DeletedAttachmentIds.Any())
            {
                var deleteValidation = await DeleteAttachmentCases(caseEntity, request.DeletedAttachmentIds);
                if (!deleteValidation.IsValid)
                    return deleteValidation;
            }

            if (request.AttachmentCases != null && request.AttachmentCases.Any())
            {
                UpdateAttachmentCases(caseEntity, request.AttachmentCases);

            }

            if (request.CaseRelations != null)
                UpdateCaseRelations(caseEntity, request.CaseRelations);

            UpdateCategoriesAndOpeningKeys(caseEntity, request);

            return (true, string.Empty);
        }

        /// <summary>
        /// Updates the case stage with new pleading stage and status if provided.
        /// </summary>
        /// <param name="caseEntity">The case entity containing stages</param>
        /// <param name="stageRequest">The stage update request</param>
        private async Task UpdateCaseStage(Case caseEntity, UpdateCaseDetailsRequest request)
        {
           var stageRequest = request.CaseStage;

            var stage = caseEntity.CaseStages?.FirstOrDefault(s => s.Id == stageRequest.Id);
            if (stage != null)
            {
                stage.LKPleadingStageId = stageRequest.LKPleadingStageId;
                stage.LkCaseStatusId = stageRequest.CaseStatusId;

                if (stageRequest.ExectionDocument.HasValue)
                    stage.ExectionDocument = stageRequest.ExectionDocument;

                stage.JudgmentNumber = stageRequest.JudgementNumber ?? stage.JudgmentNumber;
                if (stageRequest.Attachment != null)
                {
                    var FilePath = await Upload.UploadFileSmartAsync(stageRequest.Attachment, _webHostEnvironment, $"CaseStageDocs");
                    stage.FilePath = FilePath;
                    stage.FileName = Upload.GetFileName(stageRequest.Attachment.FileName);
                }

                var pleadinStage = await _unitOfWork.Repository<PleadingStage>()
                    .GetAllAsNoTracking(p => p.Id == stageRequest.LKPleadingStageId)
                    .Select(p => new
                    {
                        p.IsExecution,
                        p.LKCaseStatus.LkCaseStatusType
                    }).FirstOrDefaultAsync();

                if (pleadinStage?.IsExecution == true)
                {
                    stage.IsExecution = true;
                    if (pleadinStage.LkCaseStatusType == LkCaseStatusType.Requset)
                    {
                        caseEntity.ExecutionStatus = ExecutionStatus.SubmitRequest;
                    }
                    else
                        caseEntity.ExecutionStatus = ExecutionStatus.InProgress;

                    caseEntity.PleadingStatus = PleadingStatus.NoAction;

                    var executionRegulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                        .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim)
                        .Select(r => new { r.Id, r.NumberOfDays })
                        .FirstOrDefaultAsync();

                    if (executionRegulatoryDuration != null)
                    {
                        var now = DateTime.Now;
                        caseEntity.RegulatoryDurationId = executionRegulatoryDuration.Id;
                        caseEntity.FromRegulatoryDuration = now;
                        caseEntity.ToRegulatoryDuration = now.AddDays((double)executionRegulatoryDuration.NumberOfDays);
                    }
                    else
                    {
                        caseEntity.RegulatoryDurationId = null;
                        caseEntity.FromRegulatoryDuration = null;
                        caseEntity.ToRegulatoryDuration = null;
                    }
                }
                else if (pleadinStage != null)
                {

                    if (pleadinStage.LkCaseStatusType == LkCaseStatusType.Requset)
                    {
                        caseEntity.PleadingStatus = PleadingStatus.SubmitRequest;
                    }
                    else
                        caseEntity.PleadingStatus = PleadingStatus.NoAction;

                    caseEntity.ExecutionStatus = ExecutionStatus.NoAction;


                    stage.IsExecution = false;
                    caseEntity.RegulatoryDurationId = null;
                    caseEntity.FromRegulatoryDuration = null;
                    caseEntity.ToRegulatoryDuration = null;
                }

                stage.CaseNumber = request.Code;

            }
        }

        /// <summary>
        /// Removes all existing lawsuit requests and adds the new ones from the request.
        /// </summary>
        /// <param name="caseEntity">The case entity containing lawsuit requests</param>
        /// <param name="requests">List of lawsuit request updates</param>
        private void UpdateLawsuitRequests(Case caseEntity, List<UpdateLawsuitRequestRequest> requests)
        {

            caseEntity.LawsuitRequests = new List<LawsuitRequest>();

            foreach (var req in requests)
            {
                caseEntity.LawsuitRequests.Add(new LawsuitRequest
                {
                    CaseId = caseEntity.Id,
                    Description = req.Description
                });
            }
        }

        /// <summary>
        /// Deletes attachment cases by their IDs.
        /// </summary>
        /// <param name="caseEntity">The case entity containing attachments</param>
        /// <param name="deletedAttachmentIds">List of attachment IDs to delete</param>
        private async Task<(bool IsValid, string ErrorMessage)> DeleteAttachmentCases(Case caseEntity, List<Guid> deletedAttachmentIds)
        {
            if (caseEntity.AttachmentCases == null) return (true, string.Empty);

            var attachmentsToDelete = caseEntity.AttachmentCases
                .Where(a => deletedAttachmentIds.Contains(a.Id))
                .ToList();

            if (attachmentsToDelete.Any())
            {
                bool validateDeleteFiles = await ValidateDeleteFiles(attachmentsToDelete);
                if (!validateDeleteFiles)
                {
                    return (false, _sharedLocalizer["FileDeleteFailed"]);
                }

                foreach (var attachment in attachmentsToDelete)
                {
                    caseEntity.AttachmentCases.Remove(attachment);
                }
            }
            return (true, string.Empty);
        }

        /// <summary>
        /// Updates the secret level of existing attachment cases.
        /// </summary>
        /// <param name="caseEntity">The case entity containing attachments</param>
        /// <param name="attachmentRequests">List of attachment update requests</param>
        private async void UpdateAttachmentCases(Case caseEntity, List<UpdateAttachmentCaseRequest> attachmentRequests)
        {
            if (caseEntity.AttachmentCases == null) return;

            foreach (var attachmentRequest in attachmentRequests.Where(r => r.Id.HasValue))
            {
                var existingAttachment = caseEntity.AttachmentCases
                    .FirstOrDefault(a => a.Id == attachmentRequest.Id!.Value);

                if (existingAttachment == null)
                    continue;

                if (attachmentRequest.LkSecretLevelId.HasValue)
                    existingAttachment.LkSecretLevelId = attachmentRequest.LkSecretLevelId.Value;
            }
        }

        /// <summary>
        /// Updates existing case relations or adds new ones if no ID is provided.
        /// </summary>
        /// <param name="caseEntity">The case entity containing relations</param>
        /// <param name="relations">List of case relation updates</param>
        private void UpdateCaseRelations(Case caseEntity, List<UpdateCaseRelationRequest> relations)
        {
            caseEntity.CaseRelations ??= new List<CaseRelation>();

            caseEntity.CaseRelations.Clear();

            foreach (var rel in relations.Where(r => !string.IsNullOrWhiteSpace(r.RelatedReferenceId)))
            {
                caseEntity.CaseRelations.Add(new CaseRelation
                {
                    CaseId = caseEntity.Id,
                    RelatedReferenceId = rel.RelatedReferenceId!,
                    CaseRelationReference = rel.CaseRelationReference
                });
            }
        }

        /// <summary>
        /// Synchronizes case categories and opening keys by removing unmatched items and adding new ones.
        /// </summary>
        /// <param name="caseEntity">The case entity containing categories and opening keys</param>
        /// <param name="requestDto">The update request containing new category and opening key IDs</param>
        private void UpdateCategoriesAndOpeningKeys(Case caseEntity, UpdateCaseDetailsRequest requestDto)
        {
            if (requestDto.CaseCategories != null)
            {
                var existingCategories = caseEntity.CaseCategories.ToList();
                var newCategoryIds = requestDto.CaseCategories;

                foreach (var existing in existingCategories)
                {
                    if (!newCategoryIds.Contains(existing.CategoryId))
                    {
                        caseEntity.CaseCategories.Remove(existing);
                    }
                }

                foreach (var newId in newCategoryIds)
                {
                    if (!existingCategories.Any(c => c.CategoryId == newId))
                    {
                        caseEntity.CaseCategories.Add(new _4EPlatform.Domain.Models.CaseModels.CaseCategory { CategoryId = newId });
                    }
                }
            }

            if (requestDto.CaseOpeningKeys != null)
            {
                var existingOpeningKeys = caseEntity.CaseOpeningKeys.ToList();
                var newOpeningKeyIds = requestDto.CaseOpeningKeys;

                foreach (var existing in existingOpeningKeys)
                {
                    if (!newOpeningKeyIds.Contains(existing.OpeningKeyId))
                    {
                        caseEntity.CaseOpeningKeys.Remove(existing);
                    }
                }

                foreach (var newId in newOpeningKeyIds)
                {
                    if (!existingOpeningKeys.Any(o => o.OpeningKeyId == newId))
                    {
                        caseEntity.CaseOpeningKeys.Add(new Domain.Models.CaseModels.CaseOpeningKey { OpeningKeyId = newId });
                    }
                }
            }
        }

        /// <summary>
        /// Validates that the provided lookup IDs exist in the database.
        /// </summary>
        /// <param name="request">The update request containing lookup IDs to validate</param>
        /// <returns>Tuple indicating validation result and error message if invalid</returns>
        private async Task<(bool IsValid, string ErrorMessage)> ValidateLookupIds(UpdateCaseDetailsRequest request)
        {
            // Validate LKLawsuitTypeId
            if (request.LKLawsuitTypeId.HasValue)
            {
                var lawsuitTypeExists = await _unitOfWork.Repository<LawsuitType>()
                    .GetAllAsNoTracking(l => l.Id == request.LKLawsuitTypeId.Value).AnyAsync();

                if (!lawsuitTypeExists)
                    return (false, _sharedLocalizer["InvalidLawsuitTypeId"]);
            }

            // Validate LKPleadingStageId
            {
                var pleadingStageExists = await _unitOfWork.Repository<PleadingStage>()
                    .GetAllAsNoTracking(l => l.Id == request.CaseStage.LKPleadingStageId).AnyAsync();

                if (!pleadingStageExists)
                    return (false, _sharedLocalizer["InvalidPleadingStageId"]);
            }

            // Validate CaseStatusId
            {
                var caseStatusExists = await _unitOfWork.Repository<LkCaseStatus>()
                    .GetAllAsNoTracking(l => l.Id == request.CaseStage.CaseStatusId).AnyAsync();

                if (!caseStatusExists)
                    return (false, _sharedLocalizer["InvalidCaseStatusId"]);
            }

            // Validate LKCourtId (CourtType)
            if (request.LKCourtId.HasValue)
            {
                var courtTypeExists = await _unitOfWork.Repository<CourtType>()
                    .GetAllAsNoTracking(l => l.Id == request.LKCourtId.Value).AnyAsync();

                if (!courtTypeExists)
                    return (false, _sharedLocalizer["InvalidCourtTypeId"]);
            }

            return (true, string.Empty);
        }

        private async Task<bool> ValidateDeleteFiles(List<AttachmentCase> attachments)
        {
            var request = new CheckDeleteFileGrpc.CheckDeleteFilesRequest();
            request.Requests.AddRange(attachments.Select(a => new CheckDeleteFileGrpc.DeleteFileRequest
            {
                DocumentID = a.Id.ToString(),
                RefranceID = a.CaseId.ToString(),
            }));

            return await _documentClient.ValidateDeleteFiles(request);
        }
    }
}