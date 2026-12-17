using _4EPlatform.Application.Features.TransactionCaseFeater.Command.Validation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Application.Protos.TransactionCaseProto;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.TransactionCaseFeater.Command.Passing
{
    /// <summary>
    /// Handler for processing <see cref="PassingTranscationCaseCommand"/> to pass a transaction case into official workflow.
    /// </summary>
    public class PassingTranscationCaseHandler : IRequestHandler<PassingTranscationCaseCommand, Result<PassingTranscationCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly TransactionCaseProtoService.TransactionCaseProtoServiceClient _transactionCaseClient;
        private readonly ILookupClient _lookupClient;
        private readonly ITeamMemberRefeeral teamMemberRefeeral;
        private readonly IDocumentClient _documentClient;
        private readonly INotificationClient _notificationClient;
        public PassingTranscationCaseHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer,
            IMapper mapper, IHttpContextAccessor _httpContextAccessor, TransactionCaseProtoService.TransactionCaseProtoServiceClient transactionCaseClient,
            ILookupClient lookupClient, ITeamMemberRefeeral teamMemberRefeeral, IDocumentClient documentClient, INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _transactionCaseClient = transactionCaseClient;
            _lookupClient = lookupClient;
            this.teamMemberRefeeral = teamMemberRefeeral;
            _documentClient = documentClient;
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Handles passing a transaction case by saving case data,
        /// adding transaction and extra attachments,
        /// assigning the technical office and secretary,
        /// referring the case to the legal supervisor and adding them to the team,
        /// recording referral history,
        /// and creating the initial case stage.
        /// </summary>
        /// <returns>
        /// Returns the created or updated CaseId when the operation succeeds.
        /// </returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<Result<PassingTranscationCaseResponse>> Handle(PassingTranscationCaseCommand request, CancellationToken cancellationToken)
        {
            #region validation
            // Validate
            var validator = new PassingTranscationCaseValidator(_sharedLocalizer, _unitOfWork);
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
                    return Result<PassingTranscationCaseResponse>.Error(_sharedLocalizer["NotFound"]);

                if (caseMapped.CaseStatus == CaseStatus.PendingTeamFormation)
                    return Result<PassingTranscationCaseResponse>.Error(_sharedLocalizer["CaseStatusIsPendingTeamFormation"]);


                //caseMapped.AttachmentCases.ToList().ForEach(x => x.State = State.Deleted);

            }
            else
            {
                caseMapped = new Case();
            }
            var lKPleadingStage = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == request.Request.LKPleadingStageId).FirstOrDefault();

            MapCaseData(caseMapped, request.Request, lKPleadingStage);

            var exattachmentDeleted = request.Request.ExtraAttachments.Where(x => x.IsDeleted == true && x.Id.HasValue).Select(x => x.Id.Value).ToList();

            if (exattachmentDeleted.Any())
            {
                var attachmentsToDelete = caseMapped.AttachmentCases.Where(x => exattachmentDeleted.Contains(x.Id)).ToList();
                if (attachmentsToDelete.Any())
                {
                    bool validateDeleteFiles = await ValidateDeleteFiles(attachmentsToDelete);
                    if (!validateDeleteFiles)
                    {
                        return Result<PassingTranscationCaseResponse>.Error(_sharedLocalizer["FileDeleteFailed"]);
                    }

                    attachmentsToDelete.ForEach(x => x.State = State.Deleted);
                }
            }

            await AddAttachmentsAsync(caseMapped, request.Request.TransactionAttachments.Where(x => x.Id != null));
            await AddExtraAttachmentsAsync(caseMapped, request.Request.ExtraAttachments.Where(x => x.Id == null));

            AddCaseStage(caseMapped, request.Request, lKPleadingStage);
            var technicalOffice = await AddTeamMembersAsync(caseMapped, isUpdate);

            var referralError = await AddReferral(caseMapped, request.Request);
            if (referralError != null)
                return Result<PassingTranscationCaseResponse>.Error(referralError);
            AddReHistory(caseMapped, request.Request);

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
            addTransactionCaseRequest.TransactionRelatedStatus = 2; // Running

            var reponse = await _transactionCaseClient.AddTransactionCaseAsync(addTransactionCaseRequest);
            if (!reponse.IsSuccess)
            {
                return Result<PassingTranscationCaseResponse>.Error(_sharedLocalizer[reponse.Message]);

            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            await SendDynamicNotifications(caseMapped);

            return Result<PassingTranscationCaseResponse>.Success(new PassingTranscationCaseResponse { CaseId = caseMapped.Id }, _sharedLocalizer[message]);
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
                    FileName = Upload.GetFileName(item.File.Name),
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
                    FileName = item.FileName,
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

        private void MapCaseData(Domain.Models.CaseModels.Case caseMapped, PassingTranscationCaseRequest request, Domain.Models.LookUps.PleadingStage pleadingStage)
        {
            var lkCaseStatus = _unitOfWork.Repository<Domain.Models.LookUps.LkCaseStatus>().GetAllAsNoTracking(x => x.Id == request.LKCaseStatusId).FirstOrDefault();
            //var regularDuration = new Domain.Models.LookUps.RegulatoryDuration();
            //if (pleadingStage.IsExecution)
            //{
            //    // مطالبة بالاداء
            //    regularDuration = _unitOfWork.Repository<Domain.Models.LookUps.RegulatoryDuration>().GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim).FirstOrDefault();
            //}
            // var numberOfDays = (double)(regularDuration?.NumberOfDays ?? 0);
            caseMapped.CaseName = request.CaseName;
            caseMapped.PleadingStatus = lkCaseStatus?.PleadingStatus ?? PleadingStatus.NoAction;
            caseMapped.SummaryOfTheLawsuit = request.SummaryOfTheLawsuit;
            caseMapped.TracsactionNumber = request.TracsactionNumber;
            caseMapped.TransactionId = request.TransactionId;
            caseMapped.LKSecertLevelId = request.LKSecertLevelId;
            caseMapped.LawsuitDescription = request.LawsuitDescription;
            caseMapped.Attribution = request.Attribution;
            caseMapped.CaseStatus = request.TeamMemberType == TeamMemberType.LegalSupervisor ? CaseStatus.PendingTeamFormation : CaseStatus.Incoming;
            caseMapped.IsClaimed = true;
            caseMapped.Weight = 0;
            caseMapped.PleadingStatus = pleadingStage.IsExecution ? PleadingStatus.NoAction : PleadingStatus.EnterRequest;
            caseMapped.ExecutionStatus = pleadingStage.IsExecution ? ExecutionStatus.EnterRequest : ExecutionStatus.NoAction;
            //  caseMapped.RegulatoryDurationId = pleadingStage.IsExecution ? regularDuration?.Id : null;
            //   caseMapped.FromRegulatoryDuration = pleadingStage.IsExecution ? DateTime.Now : null;
            // caseMapped.ToRegulatoryDuration = pleadingStage.IsExecution ? DateTime.Now.AddDays(numberOfDays) : null;
            if (request.Id == null)
            {
                var random = new Random();
                var code = random.Next(0, 1000000).ToString("D6") + "#";

                caseMapped.Code = code;
            }
        }

        private void AddCaseStage(Domain.Models.CaseModels.Case caseMapped, PassingTranscationCaseRequest request, Domain.Models.LookUps.PleadingStage lKPleadingStage)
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
        private async Task<string?> AddReferral(
                Domain.Models.CaseModels.Case caseMapped,
                PassingTranscationCaseRequest request)
        {
            if (request.UserId == null)
                return null;

            var lastIndex = caseMapped.CaseTeamMembers
                .Where(x => x.teamMemberChangeType == TeamMemberChangeType.Main)
                .Max(x => x.Index);

            caseMapped.CaseTeamMembers.Add(new CaseTeamMember
            {
                teamMemberChangeType = TeamMemberChangeType.Main,
                TeamMemberType = request.TeamMemberType,
                IsActive = true,
                IsRepresntor = false,
                CaseMemberProgress = CaseMemberProgress.InProgress,
                Index = lastIndex + 1,
                UserId = request.UserId.Value
            });

            var SuperVisorId =
               await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSupervisor);

            if (!SuperVisorId.HasValue)
                return _sharedLocalizer["NoLegalSupervisorFound"];

            caseMapped.CaseTeamMembers.Add(new CaseTeamMember
            {
                teamMemberChangeType = TeamMemberChangeType.Main,
                TeamMemberType = TeamMemberType.LegalSupervisor,
                IsActive = true,
                IsRepresntor = false,
                CaseMemberProgress = CaseMemberProgress.Pending,
                Index = lastIndex + 2,
                UserId = SuperVisorId.Value
            });

            var MemberRule = await teamMemberRefeeral.GetRoleForLogiinUser(caseMapped.Id);
            var MemberRules =caseMapped?.CaseTeamMembers?.Where(x=>x.UserId == _loggedInUser)?.FirstOrDefault()?.TeamMemberType;
            if (!string.IsNullOrWhiteSpace(request.ReferralNote))
            {
                caseMapped.CaseReferrals.Add(new CaseReferral
                {
                    UserId = request.UserId,
                    Note = request.ReferralNote,
                    TeamMemberType = request.TeamMemberType,
                    FreomTeammemberType = MemberRules,
                    CreatedBy = _loggedInUser,
                    CreatedOn = DateTime.Now,
                    MemberAction = MemberAction.Referral
                });
            }

            return null;
        }


        private void AddReHistory(
             Domain.Models.CaseModels.Case caseMapped, PassingTranscationCaseRequest request)
        {


            var history = new Domain.Models.CaseModels.History()
            {
                ToTeamMember = caseMapped.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalSupervisor).FirstOrDefault(),
                Note = request.ReferralNote,
                FromMemberType = caseMapped.CaseTeamMembers.Where(x => x.UserId == _loggedInUser).Select(x => x.TeamMemberType).FirstOrDefault()
            };

            caseMapped.Histories.Add(history);
        }

        private async Task<bool> ValidateDeleteFiles(List<Domain.Models.CaseModels.AttachmentCase> attachments)
        {
            var request = new CheckDeleteFileGrpc.CheckDeleteFilesRequest();
            request.Requests.AddRange(attachments.Select(a => new CheckDeleteFileGrpc.DeleteFileRequest
            {
                DocumentID = a.Id.ToString(),
                RefranceID = a.CaseId.ToString(),
            }));

            return await _documentClient.ValidateDeleteFiles(request);
        }

        private async Task SendDynamicNotifications(Case @case)
        {



            var receiversList = @case.CaseTeamMembers?
                .Where(x => x.UserId.HasValue && (x.TeamMemberType == TeamMemberType.TechnicalOffice || x.TeamMemberType == TeamMemberType.SecretaryTechnicalOffice))
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();
            var partiesText = string.Join("\n", @case.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name}"));

            var DynamicFields = new List<DynamicFields>()
                    {
                        new DynamicFields()
                        {
                            FieldTitle = "رقم القضية",
                            FieldValue = @case.Code
                        },
                        new DynamicFields()
                        {
                            FieldTitle = "الاطراف",
                            FieldValue = partiesText
                        },
                        new DynamicFields()
                        {
                            FieldTitle = "ملخص موضوع الدعوى",
                            FieldValue = @case.SummaryOfTheLawsuit ?? string.Empty
                        },
                        new DynamicFields()
                        {
                            FieldTitle = "تاريخ الحدث",
                            FieldValue = DateTime.Now.ToString("dd/MM/yyyy")
                        },
                        new DynamicFields()
                        {
                            FieldTitle = "وقت الحدث",
                            FieldValue = DateTime.Now.ToString("hh:mm tt")
                        }      ,
                         new DynamicFields()
                            {
                                FieldTitle = "مختصر منطوق الحكم",
                                FieldValue = @case.Judgment??"",
                            }
                                };

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = receiversList,

                ActionType = ActionType.ExecutionCompleted,

                CaseId = @case.Id,
            };

            await _notificationClient.SendDynamicNotifications(NotificationReq,_loggedInUser);
        }

    }
}

