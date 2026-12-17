using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation.AddReferralFromCaseStageValidation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using UploadHelper.Helpers;
using _4EPlatform.Application.IClientGrpc.Document;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddReferralFromCaseStage
{
    public class AddReferralFromCaseStageHandler : IRequestHandler<AddReferralFromCaseStageCommand, Result<AddReferralFromCaseStageResponse>>

    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _RefferalResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly ILogger<UserClient> _logger;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly IDocumentClient _documentClient;

        public AddReferralFromCaseStageHandler(IUnitOfWork unitOfWork,
                           IWebHostEnvironment hosting,
                           IStringLocalizer<SharedResource> RefferalResourceLocalizer,
                           IMapper mapper,
                           IHttpContextAccessor _httpContextAccessor,
                           IUserClient userClient,
                           LookUpsService.LookUpsServiceClient lookUpsServiceProto,
                           ILogger<UserClient> logger,
                           ILoginUserValidation loginUserValidation,
                           INotificationClient notificationClient,
                           ITeamMemberRefeeral teamMemberReferral,
                           IDocumentClient documentClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _RefferalResourceLocalizer = RefferalResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _logger = logger;
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            _teamMemberReferral = teamMemberReferral;
            _documentClient = documentClient;
        }

        /// <summary>
        /// Handles adding a referral from a case stage including:
        /// validating input data, checking user permissions,
        /// adding referral notes, processing attachments,
        /// and updating team members' progress within the case.
        /// </summary>
        /// <param name="request">The command containing referral data, notes, and attachments.</param>
        /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
        /// <returns>
        /// Returns a success result if the referral is added successfully;
        /// otherwise, returns validation or business logic errors.
        /// </returns>
        public async Task<Result<AddReferralFromCaseStageResponse>> Handle(AddReferralFromCaseStageCommand request, CancellationToken cancellationToken)
        {
            var validation = new AddReferralFromCaseStageDTOValidation(_RefferalResourceLocalizer);
            var validationResult = validation.Validate(request._PostReferralDTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var repo = _unitOfWork.Repository<CaseTeamMember>();
            var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
                .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request._PostReferralDTO.CaseID));


            if (!IsLoginUserInTeamMebmerAndMainAndActive)
                return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["UserCan`tConnectToThisLegal"]);

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request._PostReferralDTO.CaseID);

            if (request._PostReferralDTO.ReferralNotes.Any())
            {
                var ReferralNotevalidation = new AddReferralNoteFromCaseStageDTOValidation(_RefferalResourceLocalizer);
                var ReferralNotevalidationResult = ReferralNotevalidation.Validate(request._PostReferralDTO.ReferralNotes);

                if (!ReferralNotevalidationResult.IsValid)
                    return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

                if (request._PostReferralDTO.ReferralNotes.Any(a => a.referralId == null))
                {
                    var teamMemberTypes = request._PostReferralDTO.ReferralNotes.Select(x => x.teamMemberType).Distinct().ToList();

                    var CaseRoles = await _unitOfWork.Repository<CaseTeamMember>()
                        .GetAllAsNoTracking(x => x.CaseId == request._PostReferralDTO.CaseID && teamMemberTypes.Contains(x.TeamMemberType))
                        .AnyAsync();

                    if (!CaseRoles)
                        return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["RoleMentionNotFound"]);



                    var referalsNotesTasks = request._PostReferralDTO.ReferralNotes
                        .Where(a => a.referralId == null)
                        .Select(async dto =>
                        {
                            var cr = new CaseReferral();

                            cr.TeamMemberType = dto.teamMemberType;
                            cr.MemberAction = MemberAction.Referral;
                            cr.FreomTeammemberType = CurentMemberReferral;
                            cr.CaseId = request._PostReferralDTO.CaseID;
                            cr.CreatedBy = _loggedInUser;
                            cr.CreatedOn = DateTime.Now;
                            cr.Note = dto.Note;
                            return cr;
                        });

                    var referalsNotes = (await Task.WhenAll(referalsNotesTasks)).ToList();
                    await _unitOfWork.Repository<CaseReferral>().AddRangeAsync(referalsNotes);
                    await _unitOfWork.SaveChangesAsync();


                }
                else
                {
                    var referalsNotesToUpdate = request._PostReferralDTO.ReferralNotes.Where(a => a.referralId != null).Select(dto =>
                    {
                        var CurrentCase = _unitOfWork.Repository<Case>()
                                   .GetAllAsTracking(x => x.Id == request._PostReferralDTO.CaseID)
                                   .FirstOrDefault();

                        var existingNote = CurrentCase.CaseReferrals.FirstOrDefault(x => x.Id == dto.referralId);
                        if (existingNote != null)
                        {
                            existingNote.Note = dto.Note;
                            existingNote.TeamMemberType = dto.teamMemberType;
                            existingNote.MemberAction = MemberAction.Referral;
                        }
                        return existingNote;
                    }).Where(a => a != null).ToList();
                    await _unitOfWork.Repository<CaseReferral>().UpdateRangeAsync(referalsNotesToUpdate);
                    await _unitOfWork.SaveChangesAsync();
                }


            }



            if (request._PostReferralDTO.AdditionalAttachment.Any())
            {
                var Newattachments = new List<AttachmentCase>();
                var Oldattachments = new List<AttachmentCase>();

                var DataBaseAttachments = await _unitOfWork.Repository<AttachmentCase>()
                    .GetAllAsTracking(x => x.CaseId == request._PostReferralDTO.CaseID && x.IsAttachmentMain == false)
                    .ToListAsync();

                var requestIds = request._PostReferralDTO.AdditionalAttachment
                                                         .Where(x => x.AttachmentId.HasValue)
                                                         .Select(x => x.AttachmentId.Value)
                                                         .ToHashSet();

                var attachmentsToDelete = DataBaseAttachments.Where(x => !requestIds.Contains(x.Id)).ToList();

                if (attachmentsToDelete.Any())
                {
                    bool validateDeleteFiles = await ValidateDeleteFiles(attachmentsToDelete);
                    if (!validateDeleteFiles)
                    {
                        return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["FileDeleteFailed"]);
                    }

                    foreach (var item in attachmentsToDelete)
                    {
                        item.State = State.Deleted;
                    }
                }

                foreach (var attachmentDto in request._PostReferralDTO.AdditionalAttachment)
                {
                    var existingAttachment = DataBaseAttachments
                        .FirstOrDefault(x => x.Id == attachmentDto.AttachmentId);

                    if (attachmentDto.AttachmentFile != null)
                    {
                        var attachment = new AttachmentCase();

                        attachment.FileName = Upload.GetFileName(attachmentDto.FileName);
                        attachment.Name = attachmentDto.Name;
                        attachment.FileUrl = await Upload.UploadFileSmartAsync(attachmentDto.AttachmentFile, _hosting, $"Share/{Guid.NewGuid()}ShareAttachments");
                        attachment.LkAttachmentTypeId = attachmentDto.LkAttachmentTypeId;
                        attachment.Description = attachmentDto.Description;
                        attachment.Note = attachmentDto.Note;
                        attachment.LkSecretLevelId = attachmentDto.LkSecretLevelId;
                        attachment.IsAttachmentMain = false;
                        attachment.CaseAttachmentType = CaseAttachmentType.Normal;
                        attachment.UrlType = UrlType.Legal;
                        attachment.CaseId = request._PostReferralDTO.CaseID;
                        Newattachments.Add(attachment);
                    }
                    else if (existingAttachment != null)
                    {
                        var res = await CheckWeightLkSecret(
                            attachmentDto.LkSecretLevelId.ToString(),
                            existingAttachment.LkSecretLevelId.ToString());

                        if (!res)
                            return Result<AddReferralFromCaseStageResponse>
                                .Error(_RefferalResourceLocalizer["YouCantMakeSecretLevellowOnlyBigger"]);

                        existingAttachment.LkSecretLevelId = attachmentDto.LkSecretLevelId;

                        Oldattachments.Add(existingAttachment);
                    }
                }

                if (Newattachments.Any())
                    await _unitOfWork.Repository<AttachmentCase>().AddRangeAsync(Newattachments);

                var toUpdate = Oldattachments.Concat(attachmentsToDelete).ToList();

                if (toUpdate.Any())
                    await _unitOfWork.Repository<AttachmentCase>().UpdateRangeAsync(toUpdate);

                await _unitOfWork.SaveChangesAsync();
            }


            var casestage = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>().GetAllAsTracking(a => a.Id == request._PostReferralDTO.CaseStageID).FirstOrDefaultAsync();

            if (casestage == null || casestage.LKPleadingStage == null || casestage.LKPleadingStage.IsExecution != true)
                return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["PleadingStageShouldBeExecution"]);

            var SecrterAndSupervisor = await _unitOfWork.Repository<CaseTeamMember>()
                                               .GetAllAsTracking(x => x.CaseId == request._PostReferralDTO.CaseID &&
                                                                      (x.TeamMemberType == TeamMemberType.LegalSecretary ||
                                                                       x.TeamMemberType == TeamMemberType.LegalSupervisor ||
                                                                       x.TeamMemberType == TeamMemberType.LegalStudy) &&
                                                                      x.IsRepresntor == false &&
                                                                      x.teamMemberChangeType == TeamMemberChangeType.Main &&
                                                                      x.StageTeamMemberType != StageTeamMemberType.Pleading &&
                                                                      x.IsActive == true)
                                                .ToListAsync();

            var CurrentTeammember = SecrterAndSupervisor.Where(x => x.UserId == _loggedInUser).FirstOrDefault();

            if (CurrentTeammember == null)
                return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["CurrentUserNoSecrterOrSupervisor"]);


            if (CurrentTeammember.TeamMemberType == TeamMemberType.LegalSecretary)
            {
                CurrentTeammember.CaseMemberProgress = CaseMemberProgress.Finished;
                var Supervisor = SecrterAndSupervisor.Where(x => x.TeamMemberType == TeamMemberType.LegalSupervisor).FirstOrDefault();
                if (Supervisor == null)
                    return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["NoSupervisor"]);

                Supervisor.CaseMemberProgress = CaseMemberProgress.InProgress;
                Supervisor.Case.CaseStatus = CaseStatus.PendingTeamFormationExecution;

            }
            else if (CurrentTeammember.TeamMemberType == TeamMemberType.LegalSupervisor)
            {
                CurrentTeammember.CaseMemberProgress = CaseMemberProgress.Finished;
                var study = SecrterAndSupervisor.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy).FirstOrDefault();
                if (study == null)
                    return Result<AddReferralFromCaseStageResponse>.Error(_RefferalResourceLocalizer["Nostudy"]);
                study.CaseMemberProgress = CaseMemberProgress.InProgress;
                study.Case.CaseStatus = CaseStatus.UnderPreparation;
            }




            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(SecrterAndSupervisor);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Result<AddReferralFromCaseStageResponse>.Success(new AddReferralFromCaseStageResponse(), _RefferalResourceLocalizer["AddSuccessfully"]);


        }

        public async Task<bool> CheckWeightLkSecret(string SubWeight, string MainWeight)

        {
            try
            {
                if (SubWeight == null || MainWeight == null)
                {
                    return false;
                }
                var request = new RequestCheckWeightLkSecret
                {
                    SubWeightId = SubWeight,
                    MainWeightId = MainWeight
                };
                var res = await _lookUpsServiceProto.CheckWeightLkSecretAsync(request);
                return res.IsSuccess;


            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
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
