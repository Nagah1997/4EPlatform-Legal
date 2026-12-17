using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing;
using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Validation;
using _4EPlatform.Application.IClientGrpc.Lookup;
using _4EPlatform.Application.Protos.TransactionCaseProto;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using UploadHelper.Helpers;
using static Grpc.Core.Metadata;
using System.IO;
using _4EPlatform.Application.IClientGrpc.Document;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Draft
{
    /// <summary>
    /// Handler for processing <see cref="DraftTranscationCaseCommand"/> to save a transaction case as a draft.
    /// </summary>
    public class DraftTranscationCaseHandler: IRequestHandler<DraftTranscationCaseCommand, Result<DraftTranscationCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly TransactionCaseProtoService.TransactionCaseProtoServiceClient _transactionCaseClient;
        private readonly ILookupClient _lookupClient;
        private readonly IDocumentClient _documentClient;

        public DraftTranscationCaseHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper, 
            TransactionCaseProtoService.TransactionCaseProtoServiceClient transactionCaseClient, ILookupClient lookupClient, IHttpContextAccessor _httpContextAccessor, IDocumentClient documentClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _transactionCaseClient = transactionCaseClient;
            _lookupClient = lookupClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _documentClient = documentClient;
        }

        /// <summary>
        /// Handles drafting a transaction case by saving case data,
        /// adding transaction and additional attachments,
        /// assigning the technical office and secretary to the case team,
        /// and creating the initial case stage.
        /// </summary>
        /// <returns>
        /// Returns the created or updated CaseId when the operation succeeds.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<Result<DraftTranscationCaseResponse>> Handle(DraftTranscationCaseCommand request, CancellationToken cancellationToken)
        {
            #region validation
            // Validate
            var validator = new DraftTranscationCaseValidator( _sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            #endregion
            var caseMapped = new Domain.Models.CaseModels.Case();
            var message = string.Empty;
            var addTransactionCaseRequest = new AddTransactionCaseRequest();
            var isUpdate = request.Request.Id != null;

            if (isUpdate)
            {
                caseMapped = _unitOfWork.Repository<Case>()
                    .GetAllAsTracking(x => x.Id == request.Request.Id)
                    .FirstOrDefault();

                if (caseMapped == null)
                    return Result<DraftTranscationCaseResponse>.Error(_sharedLocalizer["NotFound"]);

                var exattachmentDeleted = request.Request.ExtraAttachments.Where(x => x.IsDeleted == true && x.Id.HasValue).Select(x => x.Id.Value).ToList();
                var attachmentDeleted = request.Request.TransactionAttachments.Where(x => x.IsDeleted == true && x.Id.HasValue).Select(x => x.Id.Value).ToList();

                var allDeletedAttachmentIds = new List<Guid>();
                allDeletedAttachmentIds.AddRange(exattachmentDeleted);
                allDeletedAttachmentIds.AddRange(attachmentDeleted);

                if (allDeletedAttachmentIds.Any())
                {
                    var attachmentsToDelete = caseMapped.AttachmentCases.Where(x => allDeletedAttachmentIds.Contains(x.Id)).ToList();
                    if (attachmentsToDelete.Any())
                    {
                        bool validateDeleteFiles = await ValidateDeleteFiles(attachmentsToDelete);
                        if (!validateDeleteFiles)
                        {
                            return Result<DraftTranscationCaseResponse>.Error(_sharedLocalizer["FileDeleteFailed"]);
                        }

                        attachmentsToDelete.ForEach(x => x.State = State.Deleted);
                    }
                }
            }
            else
            {
                caseMapped = new Case();
            }
            var lKPleadingStage = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == request.Request.LKPleadingStageId).FirstOrDefault();

            MapCaseData(caseMapped, request.Request , lKPleadingStage);

            await AddAttachmentsAsync(caseMapped, request.Request.TransactionAttachments.Where(x => x.Id == null && x.IsDeleted == false));
            await AddExtraAttachmentsAsync(caseMapped, request.Request.ExtraAttachments.Where(x => x.Id == null && x.IsDeleted == false));

            AddCaseStage(caseMapped, request.Request , lKPleadingStage);
            await AddTeamMembersAsync(caseMapped, isUpdate);

            if (isUpdate)
            {
                await _unitOfWork.Repository<Case>().UpdateAsync(caseMapped);
                message = "UpdateSuccessfully";
            }
            else
            {
                await _unitOfWork.Repository<Case>().AddAsync(caseMapped);
                message = "AddedSuccessfully";
            }
            addTransactionCaseRequest.ReferenceId = caseMapped.Id.ToString();
            addTransactionCaseRequest.TransactionId = caseMapped.TransactionId.ToString();
            addTransactionCaseRequest.TransactionRelatedStatus = 1; // Draft

            var reponse = await _transactionCaseClient.AddTransactionCaseAsync(addTransactionCaseRequest);
            if (!reponse.IsSuccess)
            {
                return Result<DraftTranscationCaseResponse>.Error(_sharedLocalizer[reponse.Message]);

            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<DraftTranscationCaseResponse>.Success(new DraftTranscationCaseResponse { CaseId = caseMapped.Id }, _sharedLocalizer[message]);
        }

        private async Task AddExtraAttachmentsAsync(
           Domain.Models.CaseModels.Case caseMapped,
           IEnumerable<ExtraAttachmentsDTO> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;

            foreach (var item in attachments)
            {
                var filePath = await Upload.UploadFileSmartAsync(
                    item.File,
                    _hosting,
                    $"Case/{Guid.NewGuid()}/CaseAttachments");

                var attachment = new Domain.Models.CaseModels.AttachmentCase
                {
                    FileName = Upload.GetFileName(item.File.FileName),
                    FileUrl = filePath,
                    Note = item.Note,
                    Description = item.Description,
                    LkSecretLevelId = item.LkSecretLevelId,
                    LkAttachmentTypeId = item.LkAttachmentTypeId,
                    Name = item.Name,
                    CaseId = caseMapped.Id,
                    CaseAttachmentType = CaseAttachmentType.Transaction,
                    UrlType = UrlType.Legal,
                    IsAttachmentMain = false
                };

                caseMapped.AttachmentCases.Add(attachment);
            }

        }

        private async Task AddAttachmentsAsync(
                Domain.Models.CaseModels.Case caseMapped,
                IEnumerable<TransactionAttachmentsDTO> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;

            foreach (var item in attachments)
            {


                var attachment = new Domain.Models.CaseModels.AttachmentCase
                {
                    FileName = Upload.GetFileName(item.FileName),
                    FileUrl = item.FileUrl,
                    Note = item.Note,
                    Description = item.Description,
                    LkSecretLevelId = item.LkSecretLevelId,
                    LkAttachmentTypeId = item.LkAttachmentTypeId,
                    Name = item.Name,
                    CaseId = caseMapped.Id,
                    CaseAttachmentType = CaseAttachmentType.Transaction,
                    UrlType = UrlType.Transaction,
                    IsAttachmentMain = true
                };

                caseMapped.AttachmentCases.Add(attachment);
            }

        }

        private void MapCaseData(Domain.Models.CaseModels.Case caseMapped, DraftTranscationCaseRequest request , Domain.Models.LookUps.PleadingStage pleadingStage)
        {
            var lkCaseStatus = _unitOfWork.Repository<Domain.Models.LookUps.LkCaseStatus>().GetAllAsNoTracking(x => x.Id == request.LKCaseStatusId).FirstOrDefault();
            //var regularDuration = new Domain.Models.LookUps.RegulatoryDuration();
            //if (pleadingStage.IsExecution)
            //{
            //    // مطالبة بالاداء
            //    regularDuration = _unitOfWork.Repository<Domain.Models.LookUps.RegulatoryDuration>().GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim).FirstOrDefault();
            //}
          //  var numberOfDays = (double)(regularDuration?.NumberOfDays ?? 0);
            caseMapped.CaseName = request.CaseName;
            caseMapped.SummaryOfTheLawsuit = request.SummaryOfTheLawsuit;
            caseMapped.TracsactionNumber = request.TracsactionNumber;
            caseMapped.TransactionId = request.TransactionId;
            caseMapped.LKSecertLevelId = request.LKSecertLevelId;
            caseMapped.LawsuitDescription = request.LawsuitDescription;
            caseMapped.Attribution = request.Attribution;
            caseMapped.CaseStatus = CaseStatus.Incoming;
            caseMapped.IsClaimed = true;
            caseMapped.Weight = 0;
            caseMapped.PleadingStatus = pleadingStage.IsExecution ? PleadingStatus.NoAction : PleadingStatus.EnterRequest;
            caseMapped.ExecutionStatus = pleadingStage.IsExecution ? ExecutionStatus.EnterRequest : ExecutionStatus.NoAction;
            caseMapped.PleadingStatus = lkCaseStatus?.PleadingStatus ?? PleadingStatus.NoAction;
          //  caseMapped.RegulatoryDurationId = pleadingStage.IsExecution ? regularDuration?.Id : null;
          //  caseMapped.FromRegulatoryDuration = pleadingStage.IsExecution ? DateTime.Now : null;
          //  caseMapped.ToRegulatoryDuration = pleadingStage.IsExecution ? DateTime.Now.AddDays(numberOfDays) : null;
            if (request.Id == null)
            {
                var random = new Random();
                var code = random.Next(0, 1000000).ToString("D6") + "#";

                caseMapped.Code = code;
            }

        }

        private void AddCaseStage(Domain.Models.CaseModels.Case caseMapped, DraftTranscationCaseRequest request , Domain.Models.LookUps.PleadingStage lKPleadingStage)
        {
            var stage = caseMapped.CaseStages.FirstOrDefault();
           if (stage == null)
            {
                caseMapped.CaseStages.Add(new Domain.Models.CaseModels.CaseStage
                {
                    LKPleadingStageId = request.LKPleadingStageId,
                    LkCaseStatusId = request.LKCaseStatusId,
                    CaseStageStatus = CaseStageStatus.Inprogress,
                    Index = 0,
                    JudgmentNumber = request.JudgmentNumber,
                    ExectionDocument = request.ExectionDocument,
                    IsExecution = lKPleadingStage?.IsExecution ?? false,
                    CaseStageType = CaseStageType.Main
                });
            }
            else
            {
                stage.LKPleadingStageId = request.LKPleadingStageId;
                stage.LkCaseStatusId = request.LKCaseStatusId;
                stage.CaseStageStatus = CaseStageStatus.Inprogress;
                stage.Index = 0;
                stage.JudgmentNumber = request.JudgmentNumber;
                stage.ExectionDocument = request.ExectionDocument;
                stage.IsExecution = lKPleadingStage?.IsExecution ?? false;
                stage.CaseStageType = CaseStageType.Main;
            }

        }
        private async Task<Guid> AddTeamMembersAsync(Case caseMapped, bool isUpdate)
        {
            var technicalOffice =
                await _lookupClient.GetDefaultUser(DefaultUserType.Study, TeamMemberType.TechnicalOffice);

            if (technicalOffice == null)
                return Guid.Empty;

            var existingTechnicalOffice = caseMapped.CaseTeamMembers
                .FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice);

            var existingSecretary = caseMapped.CaseTeamMembers
                .FirstOrDefault(x => x.TeamMemberType == TeamMemberType.SecretaryTechnicalOffice);

            // =============================
            // حالة إن الـ login هو نفسه الـ default office
            // =============================
            if (_loggedInUser == technicalOffice)
            {
                if (existingTechnicalOffice == null)
                {
                    caseMapped.CaseTeamMembers.Add(new CaseTeamMember
                    {
                        teamMemberChangeType = TeamMemberChangeType.Main,
                        TeamMemberType = TeamMemberType.TechnicalOffice,
                        IsActive = true,
                        IsRepresntor = false,
                        CaseMemberProgress = CaseMemberProgress.Finished,
                        Index = 0,
                        UserId = _loggedInUser
                    });
                }
                else
                {
                    existingTechnicalOffice.UserId = _loggedInUser;
                    existingTechnicalOffice.IsActive = true;
                    existingTechnicalOffice.CaseMemberProgress = CaseMemberProgress.Finished;
                }

                // لو فيه سكرتير قديم امسحيه (لأن هو نفسه المكتب)
                if (existingSecretary != null)
                {
                    existingSecretary.State = State.Deleted;
                }
            }
            else
            {
                // =============================
                // المكتب = default user
                // السكرتير = login user
                // =============================

                if (existingTechnicalOffice == null)
                {
                    caseMapped.CaseTeamMembers.Add(new CaseTeamMember
                    {
                        teamMemberChangeType = TeamMemberChangeType.Main,
                        TeamMemberType = TeamMemberType.TechnicalOffice,
                        IsActive = true,
                        IsRepresntor = false,
                        CaseMemberProgress = CaseMemberProgress.Finished,
                        Index = 0,
                        UserId = technicalOffice.Value
                    });
                }
                else
                {
                    existingTechnicalOffice.UserId = technicalOffice.Value;
                    existingTechnicalOffice.IsActive = true;
                }

                if (existingSecretary == null)
                {
                    caseMapped.CaseTeamMembers.Add(new CaseTeamMember
                    {
                        teamMemberChangeType = TeamMemberChangeType.Main,
                        TeamMemberType = TeamMemberType.SecretaryTechnicalOffice,
                        IsActive = true,
                        IsRepresntor = false,
                        CaseMemberProgress = CaseMemberProgress.Finished,
                        Index = 1,
                        UserId = _loggedInUser
                    });
                }
                else
                {
                    existingSecretary.UserId = _loggedInUser;
                    existingSecretary.IsActive = true;
                }
            }

            return technicalOffice.Value;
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
