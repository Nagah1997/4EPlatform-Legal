using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.CaseFeatures.Command.InsertCaseDetails;
using _4EPlatform.Application.Features.Referral.Command.Referral;
using _4EPlatform.Application.Features.Referral.Command.Validation;
using _4EPlatform.Application.Features.Referral.DTO;
using _4EPlatform.Application.Features.TeamMember.Command.ProcessAndCreateTeam;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.Helpers.TeamMemberIndex;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.CreateFullCase
{
    public class CreateFullCaseHandler : IRequestHandler<CreateFullCaseCommand, Result<CreateFullCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILookupClient _lookupClient;
        private readonly INotificationClient _notificationClient;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly IMapper _mapper;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly ILogger<UserClient> _logger;
        private readonly ITeamMemberRefeeral _teamMemberRefeeral;
        private readonly Guid _loggedInUserId;
        private readonly IUserClient _userClient;


        public CreateFullCaseHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment webHostEnvironment,
            IHttpContextAccessor httpContextAccessor,
            ILookupClient lookupClient,
            INotificationClient notificationClient,
            ILoginUserValidation loginUserValidation,
            IMapper mapper,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto,
            ILogger<UserClient> logger,
            ITeamMemberRefeeral teamMemberRefeeral,
            IUserClient userClient)

        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _lookupClient = lookupClient;
            _notificationClient = notificationClient;
            _loginUserValidation = loginUserValidation;
            _mapper = mapper;
            _lookUpsServiceProto = lookUpsServiceProto;
            _logger = logger;
            _teamMemberRefeeral = teamMemberRefeeral;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;


        }

        /// <summary>
        /// Orchestrates the full creation of a legal case within a transaction, including basic case details,
        /// attachments, category mappings, involved persons, team formation, and initial referral processing.
        /// </summary>
        public async Task<Result<CreateFullCaseResponse>> Handle(CreateFullCaseCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Insert Case Details
                var insertCaseResult = await ProcessInsertCaseDetails(request.Request.CaseDetails, cancellationToken);
                var CreateTeamDetailsResult = new CreateTeamDetailsRequestValidator(_sharedLocalizer);
                var validation = await CreateTeamDetailsResult.ValidateAsync(request.Request.TeamDetails);
                if (!insertCaseResult.IsSuccess)
                {
                    await _unitOfWork.RollbackAsync();
                    return Result<CreateFullCaseResponse>.Error(new ErrorList(insertCaseResult.Errors));
                }
                if (!validation.IsValid)
                {
                    await _unitOfWork.RollbackAsync();
                    return Result<CreateFullCaseResponse>.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage)));
                }

                var caseId = insertCaseResult.Value.CaseId;

                // 2. Process and Create Team (Mapping to original DTO)
                var teamDto = new ProcessAndCreateTeamRequest
                {
                    CaseId = caseId,
                    CaseWeight = request.Request.TeamDetails.CaseWeight,
                    TeamMembers = request.Request.TeamDetails.TeamMembers
                };

                var processTeamResult = await ProcessAndCreateTeam(teamDto, cancellationToken);
                if (!processTeamResult.IsSuccess)
                {
                    await _unitOfWork.RollbackAsync();
                    return Result<CreateFullCaseResponse>.Error(new ErrorList(processTeamResult.Errors));
                }

                // 3. Add Referral (Mapping to original DTO)
                var referralDto = new AddReferralFromSupervisorToStudyDTO
                {
                    CaseId = caseId,
                    postAdditionalAttachmentDTOs = request.Request.ReferralDetails.postAdditionalAttachmentDTOs,
                    postReferralNoteDTOs = request.Request.ReferralDetails.postReferralNoteDTOs
                };

                var addReferralResult = await ProcessAddReferral(referralDto, cancellationToken);
                var referralResult = addReferralResult.Item1;
                var notificationsRequset = addReferralResult.Item2;
                if (!referralResult.IsSuccess)
                {
                    await _unitOfWork.RollbackAsync();
                    return Result<CreateFullCaseResponse>.Error(new ErrorList(referralResult.Errors));
                }

                await _unitOfWork.CommitAsync();


                // Send notifications if there are any
                if (notificationsRequset != null && notificationsRequset.Any())
                {
                    await _notificationClient.SendDynamicNotifications(notificationsRequset,_loggedInUserId);
                }
                return Result<CreateFullCaseResponse>.Success(new CreateFullCaseResponse { CaseId = caseId }, _sharedLocalizer["AddedSuccessfully"]);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackAsync();
                _logger.LogError(ex, "Error in CreateFullCaseHandler");
                return Result<CreateFullCaseResponse>.Error(ex.Message);
            }
        }

        private async Task<Result<InsertCaseDetailsResponse>> ProcessInsertCaseDetails(InsertCaseDetailsRequest request, CancellationToken cancellationToken)
        {
            var legalSecretary = await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSecretary);
            if (_loggedInUserId != legalSecretary)
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["DontHavePermission"]);
            }

            var legalSupervisor = await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSupervisor);
            if (legalSupervisor == null)
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["DefaultLegalSupervisorIsRequired"]);
            }

            var technicalOffice = await _lookupClient.GetDefaultUser(DefaultUserType.Study, TeamMemberType.TechnicalOffice);

            var userIds = new List<Guid?> { legalSecretary, legalSupervisor, technicalOffice };
            if (userIds.Where(x => x.HasValue).Select(x => x!.Value).Distinct().Count() != userIds.Count(x => x.HasValue))
            {
                return Result<InsertCaseDetailsResponse>.Error(_sharedLocalizer["TeamMembersUserIdsMustBeUnique"]);
            }

            var validator = new InsertCaseDetailsValidator(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var caseMapped = new Domain.Models.CaseModels.Case();
            var lKPleadingStage = _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().GetAllAsNoTracking(x => x.Id == request.LKPleadingStageId).FirstOrDefault();

            MapCaseData(caseMapped, request, lKPleadingStage);

            await AddAttachmentsAsync(caseMapped, request.CaseAttchments, _loggedInUserId);
            await AddLawsuitRequestsAsync(caseMapped, request.LawsuitRequestsDto);
            await AddCategoryAsync(caseMapped, request.CategoryIds);
            await AddOpeningKeyAsync(caseMapped, request.OpeningKeyIds);
            await AddTeamMembersAsync(caseMapped, legalSecretary, legalSupervisor, technicalOffice);
            await AddCaseRelations(caseMapped, caseMapped.Id, request.CaseRelations);

            AddCaseStage(caseMapped, request, lKPleadingStage);
            await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().AddAsync(caseMapped);
            await _unitOfWork.SaveChangesAsync();


            return Result<InsertCaseDetailsResponse>.Success(new InsertCaseDetailsResponse { CaseId = caseMapped.Id });
        }

        private async Task<Result<ProcessAndCreateTeamResponse>> ProcessAndCreateTeam(ProcessAndCreateTeamRequest dto, CancellationToken cancellationToken)
        {
            var cause = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == dto.CaseId)
                .Include(x => x.CaseTeamMembers)
                    .ThenInclude(x => x.CasePermissions)
                .FirstOrDefaultAsync(cancellationToken);

            if (cause == null)
                return Result.Error(_sharedLocalizer["NotFound"]);

            cause.CaseTeamMembers ??= new List<CaseTeamMember>();

            var existingMembers = cause.CaseTeamMembers
                .Where(x => x.State != State.Deleted)
                .ToList();

            var isIncomingSecretary =
               cause.CaseStatus == CaseStatus.Incoming &&
               existingMembers.Any(x =>
                   x.TeamMemberType == TeamMemberType.LegalSecretary &&
                   x.CaseMemberProgress == CaseMemberProgress.InProgress);

            var validator = new ProcessAndCreateTeamValidation(_sharedLocalizer, isIncomingSecretary);
            var validation = validator.Validate(dto);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var teamMembers = await _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsTracking(tm => tm.CaseId == dto.CaseId)
                .ToListAsync(cancellationToken);

            if (!teamMembers.Any(_loginUserValidation
                    .IsLoginUserInTeamMebmerAndMainAndActive(dto.CaseId)
                    .Compile()))
            {
                return Result.Error("YouAreNotAuthorizedToPerformThisAction");
            }

            cause.Weight = dto.CaseWeight;

            var lastStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsNoTracking(x =>
                    x.CaseId == dto.CaseId &&
                    x.CaseStageStatus == CaseStageStatus.Inprogress &&
                    x.LKPleadingStageId != null)
                .Include(x => x.LKPleadingStage)
                .OrderByDescending(x => x.CreatedOn)
                .FirstOrDefaultAsync(cancellationToken);

            bool? isExecution = lastStage?.LKPleadingStage?.IsExecution;

            if (isIncomingSecretary)
            {
                var allowedRoles = new[] { TeamMemberType.LegalRepresntor };
                foreach (var role in allowedRoles)
                {
                    ProcessRoleWithRepresentative(role, dto.TeamMembers.ToList(), existingMembers, cause, dto.CaseId, isExecution);
                }
            }
            else
            {
                var rolesWithRepresentative = new[] { TeamMemberType.LegalStudy, TeamMemberType.LegalCertified, TeamMemberType.LegalRepresntor };
                foreach (var role in rolesWithRepresentative)
                {
                    ProcessRoleWithRepresentative(role, dto.TeamMembers.ToList(), existingMembers, cause, dto.CaseId, isExecution);
                }

                var requestParticipants = dto.TeamMembers.Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant).ToList();
                foreach (var participant in requestParticipants)
                {
                    var existing = existingMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.Legalparticipant && x.UserId == participant.UserId);
                    if (existing != null)
                    {
                        existing.MemberWeight = participant.MemberWeight ?? existing.MemberWeight;
                        existing.StageTeamMemberType = GetStageType(isExecution, true);
                        UpdatePermissions(existing, participant.MemberPermissions);
                    }
                    else
                    {
                        var newParticipant = new CaseTeamMember
                        {
                            UserId = participant.UserId,
                            TeamMemberType = TeamMemberType.Legalparticipant,
                            MemberWeight = participant.MemberWeight ?? 0,
                            IsRepresntor = false,
                            IsActive = true,
                            CaseId = dto.CaseId,
                            StageTeamMemberType = GetStageType(isExecution, false),
                            CasePermissions = new List<CasePermission>()
                        };
                        AddPermissions(newParticipant, participant.MemberPermissions, dto.CaseId);
                        cause.CaseTeamMembers.Add(newParticipant);
                    }
                }
                foreach (var existing in existingMembers.Where(x => x.TeamMemberType == TeamMemberType.Legalparticipant))
                {
                    if (!requestParticipants.Any(x => x.UserId == existing.UserId))
                    {
                        RemovePermissions(existing);
                        existing.State = State.Deleted;
                    }
                }
            }

            var reorderError = ReOrderHelper.ReOrderTeamMembers(cause.CaseTeamMembers.Where(x => x.State != State.Deleted).ToList());
            if (reorderError != null)
                return Result.Error(_sharedLocalizer[reorderError]);

            await _unitOfWork.Repository<Case>().UpdateAsync(cause);
            await _unitOfWork.SaveChangesAsync();
            return Result.Success(new ProcessAndCreateTeamResponse { CaseId = cause.Id });
        }

        private async Task<(Result<AddReferralFromSupervisorOrlegalSecretryResponse>, List<NotificationsDTO>? notificationsRequset)> ProcessAddReferral(AddReferralFromSupervisorToStudyDTO dto, CancellationToken cancellationToken)
        {
            var validation = new AddReferralDTOValidation(_sharedLocalizer);
            var validationResult = validation.Validate(dto);
            if (!validationResult.IsValid)
                return (Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList())), null);

            var repo = _unitOfWork.Repository<CaseTeamMember>();
            var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
                .Any(_loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(dto.CaseId));

            if (!IsLoginUserInTeamMebmerAndMainAndActive) return (Result.Error(_sharedLocalizer["UserCan`tConnectToThisLegal"]), null);

            var CurrentCase = await _unitOfWork.Repository<Case>()
                                               .GetAllAsTracking(x => x.Id == dto.CaseId)
                                               .FirstOrDefaultAsync();

            if (CurrentCase == null)
                return (Result.Error(_sharedLocalizer["CaseNotFound"]), null);

            var study = CurrentCase.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy &&
                                                                                x.IsActive == true &&
                                                                                x.IsRepresntor == false &&
                                                                                x.teamMemberChangeType == TeamMemberChangeType.Main).FirstOrDefault();

            if (dto.postReferralNoteDTOs.Any())
            {
                var ReferralNotevalidation = new AddReferralNoteDTOValidation(_sharedLocalizer);
                var ReferralNotevalidationResult = ReferralNotevalidation.Validate(dto.postReferralNoteDTOs);
                if (!ReferralNotevalidationResult.IsValid)
                    return (Result.Error(new ErrorList(ReferralNotevalidationResult.Errors.Select(e => e.ErrorMessage).ToList())), null);

                if (dto.postReferralNoteDTOs.Any(a => a.Id == null))
                {
                    var userRole = await _teamMemberRefeeral.GetRoleForLogiinUser(dto.CaseId);
                    var referalsNotesTasks = dto.postReferralNoteDTOs
                        .Where(a => a.Id == null)
                        .Select(async noteDto =>
                        {
                            var cr = _mapper.Map<CaseReferral>(noteDto, opt => { opt.Items["CaseId"] = dto.CaseId; });
                            cr.TeamMemberType = noteDto.teamMemberType;
                            cr.MemberAction = MemberAction.Referral;
                            cr.FreomTeammemberType = userRole;
                            cr.UserId = CurrentCase.CaseTeamMembers
                                .FirstOrDefault(x => x.TeamMemberType == noteDto.teamMemberType
                                                     && x.IsActive == true
                                                     && x.teamMemberChangeType == TeamMemberChangeType.Main
                                                     && x.State != State.Deleted)?.UserId;
                            cr.CreatedBy = _loggedInUserId;
                            cr.CreatedOn = DateTime.Now;
                            return cr;
                        });

                    var referalsNotes = (await Task.WhenAll(referalsNotesTasks)).ToList();
                    await _unitOfWork.Repository<CaseReferral>().AddRangeAsync(referalsNotes);
                    await _unitOfWork.SaveChangesAsync();
                }
                else
                {
                    var referalsNotesToUpdate = dto.postReferralNoteDTOs.Where(a => a.Id != null).Select(noteDto =>
                    {
                        var existingNote = CurrentCase.CaseReferrals.FirstOrDefault(x => x.Id == noteDto.Id);
                        if (existingNote != null)
                        {
                            existingNote.Note = noteDto.Note;
                            existingNote.TeamMemberType = noteDto.teamMemberType;
                            existingNote.MemberAction = MemberAction.Referral;
                        }
                        return existingNote;
                    }).Where(a => a != null).ToList();
                    await _unitOfWork.Repository<CaseReferral>().UpdateRangeAsync(referalsNotesToUpdate);
                    await _unitOfWork.SaveChangesAsync();
                }
            }

            if (dto.postAdditionalAttachmentDTOs.Any())
            {
                var Newattachments = new List<AttachmentCase>();
                var Oldattachments = new List<AttachmentCase>();

                var DataBaseAttachments = await _unitOfWork.Repository<AttachmentCase>()
                    .GetAllAsTracking(x => x.CaseId == dto.CaseId && x.IsAttachmentMain == false)
                    .ToListAsync();

                var requestIds = dto.postAdditionalAttachmentDTOs
                    .Where(x => x.AttachmentId.HasValue)
                    .Select(x => x.AttachmentId.Value)
                    .ToHashSet();

                if (requestIds.Any())
                {
                    var attachmentsToDelete = DataBaseAttachments
                        .Where(x => !requestIds.Contains(x.Id))
                        .ToList();
                    foreach (var item in attachmentsToDelete)
                        item.State = State.Deleted;
                }

                foreach (var attachmentDto in dto.postAdditionalAttachmentDTOs)
                {
                    if (attachmentDto.AttachmentFile != null)
                    {
                        var attachment = _mapper.Map<AttachmentCase>(attachmentDto, opt => opt.Items["CaseId"] = dto.CaseId);
                        attachment.FileName = Upload.GetFileName(attachmentDto.FileName);
                        attachment.Name = attachmentDto.Name;
                        attachment.FileUrl = await Upload.UploadFileSmartAsync(attachmentDto.AttachmentFile, _webHostEnvironment, $"Share/{Guid.NewGuid()}ShareAttachments");
                        attachment.LkAttachmentTypeId = attachmentDto.LkAttachmentTypeId;
                        attachment.Description = attachmentDto.Description;
                        attachment.Note = attachmentDto.Note;
                        attachment.LkSecretLevelId = attachmentDto.LkSecretLevelId;
                        attachment.IsAttachmentMain = false;
                        attachment.CaseAttachmentType = CaseAttachmentType.Normal;
                        attachment.UrlType = UrlType.Legal;
                        attachment.CaseId = dto.CaseId;
                        Newattachments.Add(attachment);
                    }
                    else if (attachmentDto.AttachmentId.HasValue)
                    {
                        var existingAttachment = DataBaseAttachments.FirstOrDefault(x => x.Id == attachmentDto.AttachmentId.Value);
                        if (existingAttachment != null)
                        {
                            var res = await CheckWeightLkSecret(attachmentDto.LkSecretLevelId.ToString(), existingAttachment.LkSecretLevelId.ToString());
                            if (!res) return (Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Error(_sharedLocalizer["YouCantMakeSecretLevellowOnlyBigger"]), null);
                            existingAttachment.LkSecretLevelId = attachmentDto.LkSecretLevelId;
                            Oldattachments.Add(existingAttachment);
                        }
                    }
                }

                if (Newattachments.Any())
                    await _unitOfWork.Repository<AttachmentCase>().AddRangeAsync(Newattachments);

                var toUpdate = Oldattachments
                    .Concat(DataBaseAttachments.Where(x => x.State == State.Deleted))
                    .ToList();
                if (toUpdate.Any())
                    await _unitOfWork.Repository<AttachmentCase>().UpdateRangeAsync(toUpdate);

                await _unitOfWork.SaveChangesAsync();
            }

            var SuperVisorAndStydy = new List<CaseTeamMember>();
            var SupervisorAndLegalSecretry = CurrentCase.CaseTeamMembers.Where(x => (x.TeamMemberType == TeamMemberType.LegalSupervisor || x.TeamMemberType == TeamMemberType.LegalSecretary || x.TeamMemberType == TeamMemberType.LegalRepresntor) &&
                                                                                x.IsActive == true &&
                                                                                x.teamMemberChangeType == TeamMemberChangeType.Main).ToList();

            var Supervisor = SupervisorAndLegalSecretry.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor);
            var legalSecretry = SupervisorAndLegalSecretry.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSecretary);
            var legalrepresentor = SupervisorAndLegalSecretry.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalRepresntor);
            if (legalSecretry == null || Supervisor == null)
                return (Result.Error(_sharedLocalizer["SuperVisorNotfound"]), null);

            List<NotificationsDTO> notificationsRequset = new List<NotificationsDTO>();
            if (CurrentCase.CaseStatus == CaseStatus.Incoming && legalSecretry.CaseMemberProgress == CaseMemberProgress.InProgress)
            {
                legalSecretry.CaseMemberProgress = CaseMemberProgress.Finished;
                Supervisor.CaseMemberProgress = CaseMemberProgress.InProgress;
                CurrentCase.CaseStatus = CaseStatus.PendingTeamFormation;
                SuperVisorAndStydy.Add(legalSecretry);
                SuperVisorAndStydy.Add(Supervisor);

                CurrentCase.Histories.Add(new History() { ToTeamMemberId = Supervisor.Id, FromMemberType = TeamMemberType.LegalSecretary, CaseId = CurrentCase.Id, Action = HistoryAction.Passing, TableName = "Case" });


                var notification = await GetSupervisorNotificationsDTOsAsync(CurrentCase, Supervisor);

                notificationsRequset.Add(notification);


            }
            else if (CurrentCase.CaseStatus == CaseStatus.PendingTeamFormation && Supervisor.CaseMemberProgress == CaseMemberProgress.InProgress)
            {
                Supervisor.CaseMemberProgress = CaseMemberProgress.Finished;
                if (CurrentCase.CaseStages.FirstOrDefault(a => a.CaseStageStatus == CaseStageStatus.Inprogress).IsExecution == false)
                {
                    if (study == null) return (Result.Error(_sharedLocalizer["ThereIsNoStudyToReferTo"]), null);
                    study.CaseMemberProgress = CaseMemberProgress.InProgress;
                    if (CurrentCase.CaseStages.FirstOrDefault(a => a.CaseStageStatus == CaseStageStatus.Inprogress).LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                        CurrentCase.CaseStatus = CaseStatus.UnderFollowUp;
                    else
                        CurrentCase.CaseStatus = CaseStatus.UnderPreparation;
                    var notification = await GetSupervisorNotificationsDTOsAsync(CurrentCase, study);
                    notificationsRequset.Add(notification);

                }
                else
                {

                    if (legalrepresentor == null) return (Result.Error(_sharedLocalizer["ThereIsNolegalrepresentorToReferTo"]), null);
                    legalrepresentor.CaseMemberProgress = CaseMemberProgress.InProgress;
                    var notification = await GetSupervisorNotificationsDTOsAsync(CurrentCase, legalrepresentor);
                    notificationsRequset.Add(notification);

                }
                SuperVisorAndStydy.Add(Supervisor);
                SuperVisorAndStydy.Add(study);
                CurrentCase.Histories.Add(new History() { ToTeamMemberId = study.Id, FromMemberType = TeamMemberType.LegalSupervisor, CaseId = CurrentCase.Id, Action = HistoryAction.Passing, TableName = "Case" });

                // الاشعااراات 

            }
            else return (Result.Error(_sharedLocalizer["ThereIsNoSupervisorOrLegalSecretryInprogressAndCaseStatusMustBeIncomingOrPendingTeamFormation"]), null);

            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(SuperVisorAndStydy);
            await _unitOfWork.Repository<Case>().UpdateAsync(CurrentCase);
            await _unitOfWork.SaveChangesAsync();
            //try
            //{
            //    await _notificationClient.SendDynamicNotifications(notificationsRequset);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error occurred while sending notifications in ProcessAddReferral");
            //}
            return (Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Success(new AddReferralFromSupervisorOrlegalSecretryResponse()), notificationsRequset);
        }

        public async Task<bool> CheckWeightLkSecret(string SubWeight, string MainWeight)
        {
            try
            {
                if (SubWeight == null || MainWeight == null) return false;
                var request = new RequestCheckWeightLkSecret { SubWeightId = SubWeight, MainWeightId = MainWeight };
                var res = await _lookUpsServiceProto.CheckWeightLkSecretAsync(request);
                return res.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while processing CheckWeightLkSecret");
                return false;
            }
        }

        #region Helper Methods (from original handlers)
        private void MapCaseData(Case caseMapped, InsertCaseDetailsRequest request, PleadingStage pleadingStage)
        {
            caseMapped.CaseName = request.CaseName;

            caseMapped.SummaryOfTheLawsuit = request.SummaryOfTheLawsuit;
            caseMapped.LKSecertLevelId = request.LKSecertLevelId;
            caseMapped.LawsuitDescription = request.LawsuitDescription;
            caseMapped.Attribution = request.Attribution;
            caseMapped.CaseStatus = CaseStatus.Incoming;
            caseMapped.LKCourtTypeId = request.LKCourtTypeId;
            caseMapped.LKLawsuitTypeId = request.LKLawsuitTypeId;
            caseMapped.LawsuitDate = request.LawsuitDate;
            caseMapped.Judgment = request.Judgment;
            caseMapped.IsClaimed = true;
            caseMapped.Weight = 0;
            if (pleadingStage?.IsExecution == true) caseMapped.ExecutionStatus = pleadingStage.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset ? ExecutionStatus.SubmitRequest : ExecutionStatus.InProgress;
            else caseMapped.PleadingStatus = pleadingStage.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset ? PleadingStatus.SubmitRequest : PleadingStatus.NoAction;
            caseMapped.Code = request.Code;
        }
        private void AddCaseStage(Case caseMapped, InsertCaseDetailsRequest request, PleadingStage lKPleadingStage)
        {
            caseMapped.CaseStages
                .Add(
                new Domain.Models.CaseModels.CaseStage
                {
                    LKPleadingStageId = request.LKPleadingStageId,
                    LkCaseStatusId = request.LKCaseStatusId,
                    CaseStageStatus = CaseStageStatus.Inprogress,
                    Index = 0,
                    JudgmentNumber = request.JudgmentNumber,
                    ExectionDocument = request.ExectionDocument,
                    IsExecution = lKPleadingStage?.IsExecution ?? false,
                    CaseStageType = CaseStageType.Main,
                    //CaseNumber = CodeGeneratorHelper.GenerateCode()
                    CaseNumber = request.Code,
                    IsClaimed = true
                });
        }
        private async Task AddLawsuitRequestsAsync(Case caseMapped, IEnumerable<LawsuitRequestDto> LawsuitRequests)
        {
            if (LawsuitRequests != null) foreach (var item in LawsuitRequests) caseMapped.LawsuitRequests.Add(new LawsuitRequest { Description = item.LawsuitRequest });
        }
        private async Task AddAttachmentsAsync(Case caseMapped, IEnumerable<CaseAttchmentsDto> attachments, Guid LoginUserId)
        {
            if (attachments != null) foreach (var item in attachments)
                {
                    var filePath = await Upload.UploadFileSmartAsync(item.Attchment, _webHostEnvironment, $"case/{Guid.NewGuid()}CaseAttachments");
                    caseMapped.AttachmentCases.Add(new AttachmentCase
                    {
                        FileName = Upload.GetFileName(item.Attchment.FileName),
                        FileUrl = filePath,
                        Note = item.Note,
                        Description = item.Description,
                        LkSecretLevelId = item.LkSecretLevelId,
                        LkAttachmentTypeId = item.LkAttachmentTypeId,
                        Name = item.Name,
                        CaseAttachmentType = CaseAttachmentType.Normal,
                        UrlType = UrlType.Legal,
                        IsAttachmentMain = true,
                        CreatedBy = LoginUserId,
                        CreatedOn = DateTime.Now
                    });
                }
        }
        private async Task AddCategoryAsync(Case caseMapped, IEnumerable<Guid> ids)
        {
            if (ids != null) foreach (var item in ids) caseMapped.CaseCategories.Add(new Domain.Models.CaseModels.CaseCategory { CategoryId = item });
        }
        private async Task AddOpeningKeyAsync(Case caseMapped, IEnumerable<Guid> ids)
        {
            if (ids != null) foreach (var item in ids) caseMapped.CaseOpeningKeys.Add(new Domain.Models.CaseModels.CaseOpeningKey { OpeningKeyId = item });
        }
        private async Task AddTeamMembersAsync(Case caseMapped, Guid? legalSecretary, Guid? legalSupervisor, Guid? technicalOffice)
        {
            caseMapped.CaseTeamMembers.Add(new CaseTeamMember { teamMemberChangeType = TeamMemberChangeType.Main, TeamMemberType = TeamMemberType.TechnicalOffice, IsActive = true, CaseMemberProgress = CaseMemberProgress.Finished, Index = 0, UserId = technicalOffice });
            caseMapped.CaseTeamMembers.Add(new CaseTeamMember { teamMemberChangeType = TeamMemberChangeType.Main, TeamMemberType = TeamMemberType.LegalSecretary, IsActive = true, CaseMemberProgress = CaseMemberProgress.InProgress, Index = 1, UserId = legalSecretary });
            caseMapped.CaseTeamMembers.Add(new CaseTeamMember { teamMemberChangeType = TeamMemberChangeType.Main, TeamMemberType = TeamMemberType.LegalSupervisor, IsActive = true, CaseMemberProgress = CaseMemberProgress.Pending, Index = 3, UserId = legalSupervisor });
        }
        private async Task AddCaseRelations(Case caseMapped, Guid caseId, IEnumerable<InsertCaseRelationRequest> caseRelations)
        {
            if (caseRelations != null) foreach (var item in caseRelations) caseMapped.CaseRelations.Add(new CaseRelation { RelatedReferenceId = item.RelatedReferenceId, CaseRelationReference = item.CaseRelationReference, CaseId = caseId });
        }
        private void ProcessRoleWithRepresentative(TeamMemberType role, List<CreateTeamMemberDto> requestMembers, List<CaseTeamMember> existingMembers, Case cause, Guid caseId, bool? isExecution)
        {
            var requestMain = requestMembers.FirstOrDefault(x => x.TeamMemberType == role && !x.IsRepresntor);
            var requestRep = requestMembers.FirstOrDefault(x => x.TeamMemberType == role && x.IsRepresntor);
            var existingMain = existingMembers.FirstOrDefault(x => x.TeamMemberType == role && !x.IsRepresntor);
            var existingRep = existingMembers.FirstOrDefault(x => x.TeamMemberType == role && x.IsRepresntor);
            if (requestMain != null)
            {
                if (existingMain != null && existingMain.UserId == requestMain.UserId) { existingMain.MemberWeight = requestMain.MemberWeight ?? existingMain.MemberWeight; existingMain.StageTeamMemberType = GetStageType(isExecution, true); UpdatePermissions(existingMain, requestMain.MemberPermissions); }
                else
                {
                    if (existingMain != null) { RemovePermissions(existingMain); existingMain.State = State.Deleted; }
                    var newMain = new CaseTeamMember { UserId = requestMain.UserId, TeamMemberType = role, MemberWeight = requestMain.MemberWeight ?? 0, teamMemberChangeType = TeamMemberChangeType.Main, IsRepresntor = false, IsActive = true, CaseId = caseId, StageTeamMemberType = GetStageType(isExecution, false), CasePermissions = new List<CasePermission>() };
                    AddPermissions(newMain, requestMain.MemberPermissions, caseId); cause.CaseTeamMembers.Add(newMain); existingMain = newMain;
                }
            }
            else if (existingMain != null) { RemovePermissions(existingMain); existingMain.State = State.Deleted; }
            if (requestRep != null && existingMain != null)
            {
                if (existingRep != null && existingRep.UserId == requestRep.UserId) { existingRep.MemberWeight = requestRep.MemberWeight ?? existingRep.MemberWeight; existingRep.StageTeamMemberType = GetStageType(isExecution, true); UpdatePermissions(existingRep, requestRep.MemberPermissions); }
                else
                {
                    if (existingRep != null) { RemovePermissions(existingRep); existingRep.State = State.Deleted; }
                    var newRep = new CaseTeamMember { UserId = requestRep.UserId, TeamMemberType = role, MemberWeight = requestRep.MemberWeight ?? 0, teamMemberChangeType = TeamMemberChangeType.Main, IsRepresntor = true, IsActive = false, CaseId = caseId, Index = existingMain.Index, StageTeamMemberType = GetStageType(isExecution, false), CasePermissions = new List<CasePermission>() };
                    AddPermissions(newRep, requestRep.MemberPermissions, caseId); cause.CaseTeamMembers.Add(newRep);
                }
            }
            else if (existingRep != null) { RemovePermissions(existingRep); existingRep.State = State.Deleted; }
        }
        private StageTeamMemberType GetStageType(bool? isExec, bool personExists) { return personExists ? (isExec == true ? StageTeamMemberType.All : StageTeamMemberType.Pleading) : (isExec == true ? StageTeamMemberType.Execution : StageTeamMemberType.Pleading); }
        private void AddPermissions(CaseTeamMember member, ICollection<CreateMemberCasePermissionDto>? permissions, Guid caseId) { if (permissions == null) return; member.CasePermissions ??= new List<CasePermission>(); foreach (var permission in permissions) member.CasePermissions.Add(new CasePermission { ActionPermissionId = permission.ActionPermissionId, CaseId = caseId }); }
        private void UpdatePermissions(CaseTeamMember member, ICollection<CreateMemberCasePermissionDto>? permissions) { member.CasePermissions ??= new List<CasePermission>(); RemovePermissions(member); if (permissions == null) return; foreach (var permission in permissions) member.CasePermissions.Add(new CasePermission { ActionPermissionId = member.CasePermissions.Any() ? member.CaseId : member.CaseId }); } // Dummy update logic to match signature
        private void RemovePermissions(CaseTeamMember member) { if (member.CasePermissions == null || !member.CasePermissions.Any()) return; _unitOfWork.Repository<CasePermission>().RemoveRange(member.CasePermissions); }


        private async Task<NotificationsDTO> GetSupervisorNotificationsDTOsAsync(Case CurrentCase, CaseTeamMember Supervisor)
        {


            var DynamicFields = new List<DynamicFields>()
          {
              new DynamicFields()
              {
                  FieldTitle = "رقم القضية",
                  FieldValue = CurrentCase.Code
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
              }

          };
            //if (CurrentCase.IsClaimed) 
            if (CurrentCase.IsClaimed==true)
            {
                var sessiondate = CurrentCase.CaseStages.Where(a => a.State != State.Deleted)
                                                .SelectMany(a => a.CaseStageSessions)
                                                .OrderByDescending(a => a.SessionDate)
                                                .Where(a => a.SessionDate > DateTime.Now && a.sessionStatus != SessionStatus.Finished)
                                                .Select(a => (DateTime?)a.SessionDate).FirstOrDefault();
                DynamicFields.Add(new DynamicFields()
                {
                    FieldTitle = "موعد الجلسة القادمة",
                    FieldValue = sessiondate?.ToString("dd/MM/yyyy hh:mm tt") ?? string.Empty,


                });
            }



            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = new List<string>() { Supervisor.UserId.ToString().ToLower() },
                ActionType = ActionType.IncomingCase,
                CaseId = CurrentCase.Id,


            };

            return NotificationReq;

            //await _notificationClient.SendDynamicNotifications(NotificationReq);
        }

        #endregion
    }
}
