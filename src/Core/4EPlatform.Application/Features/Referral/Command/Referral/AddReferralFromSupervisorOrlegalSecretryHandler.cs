using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.Referral.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.IClientGrpc.Document;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.Referral.Command.Referral
{
    /// <summary>
    /// Handler for processing <see cref="AddReferralFromSupervisorOrlegalSecretryCommand"/> to create a referral note from supervisor or legal secretary.
    /// </summary>
    public class AddReferralFromSupervisorOrlegalSecretryHandler : IRequestHandler<AddReferralFromSupervisorOrlegalSecretryCommand, Result<AddReferralFromSupervisorOrlegalSecretryResponse>>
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
        private readonly ITeamMemberRefeeral teamMemberRefeeral;
        private readonly IDocumentClient _documentClient;

        public AddReferralFromSupervisorOrlegalSecretryHandler(IUnitOfWork unitOfWork,
                                   IWebHostEnvironment hosting,
                                   IStringLocalizer<SharedResource> RefferalResourceLocalizer,
                                   IMapper mapper,
                                   IHttpContextAccessor _httpContextAccessor,
                                   IUserClient userClient,
                                   LookUpsService.LookUpsServiceClient lookUpsServiceProto,
                                   ILogger<UserClient> logger,
                                   ILoginUserValidation loginUserValidation,
                                   INotificationClient notificationClient,
                                   ITeamMemberRefeeral teamMemberRefeeral,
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
            this.teamMemberRefeeral = teamMemberRefeeral;
            _documentClient = documentClient;
        }
        /// <summary>
        /// Processes a referral from a supervisor to a legal study team member or from legal secretery to supervisor, including validation, attachment
        /// handling, and updating case progress.
        /// </summary>
        /// <param name="request">The command containing referral and attachment details.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A result containing the response of the referral operation.</returns>
        public async Task<Result<AddReferralFromSupervisorOrlegalSecretryResponse>> Handle(AddReferralFromSupervisorOrlegalSecretryCommand request, CancellationToken cancellationToken)
        {

            var validation = new AddReferralDTOValidation(_RefferalResourceLocalizer);
            var validationResult = validation.Validate(request._PostReferralDTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));



            var repo = _unitOfWork.Repository<CaseTeamMember>();
            var IsLoginUserInTeamMebmerAndMainAndActive = repo.GetAllNoTracking()
                .Any(loginUserValidation.IsLoginUserInTeamMebmerAndMainAndActive(request._PostReferralDTO.CaseId));

            if (!IsLoginUserInTeamMebmerAndMainAndActive) return Result.Error(_RefferalResourceLocalizer["UserCan`tConnectToThisLegal"]);



            var CurrentCase = await _unitOfWork.Repository<Case>()
                                               .GetAllAsTracking(x => x.Id == request._PostReferralDTO.CaseId)
                                               .FirstOrDefaultAsync();


            if (CurrentCase == null)
                return Result.Error(_RefferalResourceLocalizer["CaseNotFound"]);


            var study = CurrentCase.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy &&
                                                                                x.IsActive == true &&
                                                                                x.IsRepresntor == false &&
                                                                                x.teamMemberChangeType == TeamMemberChangeType.Main).FirstOrDefault();


            if (request._PostReferralDTO.postReferralNoteDTOs.Any())
            {
                var ReferralNotevalidation = new AddReferralNoteDTOValidation(_RefferalResourceLocalizer);
                var ReferralNotevalidationResult = ReferralNotevalidation.Validate(request._PostReferralDTO.postReferralNoteDTOs);

                if (!ReferralNotevalidationResult.IsValid)
                    return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

                if (request._PostReferralDTO.postReferralNoteDTOs.Any(a => a.Id == null))
                {
                    var userRole = await teamMemberRefeeral.GetRoleForLogiinUser(request._PostReferralDTO.CaseId);

                    var teamMemberTypes = request._PostReferralDTO.postReferralNoteDTOs
                        .Select(x => x.teamMemberType)
                        .Distinct()
                        .ToList();

                    var CaseRoles = await _unitOfWork.Repository<CaseTeamMember>()
                        .GetAllAsNoTracking(x => x.CaseId == request._PostReferralDTO.CaseId && teamMemberTypes.Contains(x.TeamMemberType))
                        .AnyAsync();

                    if (!CaseRoles)
                        return Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Error(_RefferalResourceLocalizer["RoleMentionNotFound"]);


                    var referalsNotesTasks = request._PostReferralDTO.postReferralNoteDTOs
                        .Where(a => a.Id == null)
                        .Select(async dto =>
                        {
                            var cr = _mapper.Map<CaseReferral>(dto, opt =>
                            {
                                opt.Items["CaseId"] = request._PostReferralDTO.CaseId;
                            });

                            cr.TeamMemberType = dto.teamMemberType;
                            cr.MemberAction = MemberAction.Referral;
                            cr.FreomTeammemberType = userRole;
                            cr.UserId = CurrentCase.CaseTeamMembers
                                .FirstOrDefault(x => x.TeamMemberType == dto.teamMemberType
                                                     && x.IsActive == true
                                                     && x.teamMemberChangeType == TeamMemberChangeType.Main
                                                     && x.State != State.Deleted)?.UserId;

                            return cr;
                        });

                    var referalsNotes = (await Task.WhenAll(referalsNotesTasks)).ToList();
                    await _unitOfWork.Repository<CaseReferral>().AddRangeAsync(referalsNotes);
                    await _unitOfWork.SaveChangesAsync();


                }
                else
                {
                    var referalsNotesToUpdate = request._PostReferralDTO.postReferralNoteDTOs.Where(a => a.Id != null).Select(dto =>
                    {
                        var existingNote = CurrentCase.CaseReferrals.FirstOrDefault(x => x.Id == dto.Id);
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



            if (request._PostReferralDTO.postAdditionalAttachmentDTOs.Any())
            {
                var Newattachments = new List<AttachmentCase>();
                var Oldattachments = new List<AttachmentCase>();

                var DataBaseAttachments = await _unitOfWork.Repository<AttachmentCase>()
                    .GetAllAsTracking(x => x.CaseId == request._PostReferralDTO.CaseId && x.IsAttachmentMain == false)
                    .ToListAsync();

                var requestIds = request._PostReferralDTO.postAdditionalAttachmentDTOs
                                                         .Where(x => x.AttachmentId.HasValue)
                                                         .Select(x => x.AttachmentId.Value)
                                                         .ToHashSet();

                var attachmentsToDelete = DataBaseAttachments.Where(x => !requestIds.Contains(x.Id)).ToList();

                if (attachmentsToDelete.Any())
                {
                    bool validateDeleteFiles = await ValidateDeleteFiles(attachmentsToDelete);
                    if (!validateDeleteFiles)
                    {
                        return Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Error(_RefferalResourceLocalizer["FileDeleteFailed"]);
                    }

                    foreach (var item in attachmentsToDelete)
                    {
                        item.State = State.Deleted;
                    }
                }

                foreach (var attachmentDto in request._PostReferralDTO.postAdditionalAttachmentDTOs)
                {
                    var existingAttachment = DataBaseAttachments
                        .FirstOrDefault(x => x.Id == attachmentDto.AttachmentId);

                    if (attachmentDto.AttachmentFile != null)
                    {
                        var attachment = _mapper.Map<AttachmentCase>(attachmentDto, opt => opt.Items["CaseId"] = request._PostReferralDTO.CaseId);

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
                        attachment.CaseId = request._PostReferralDTO.CaseId;
                        attachment.CreatedOn = DateTime.Now;
                        attachment.CreatedBy = _loggedInUser;
                        Newattachments.Add(attachment);
                    }
                    else if (existingAttachment != null)
                    {
                        var res = await CheckWeightLkSecret(
                            attachmentDto.LkSecretLevelId.ToString(),
                            existingAttachment.LkSecretLevelId.ToString());

                        if (!res)
                            return Result<AddReferralFromSupervisorOrlegalSecretryResponse>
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

            var SuperVisorAndStydy = new List<CaseTeamMember>();

            var SupervisorAndLegalSecretry = CurrentCase.CaseTeamMembers.Where(x => (x.TeamMemberType == TeamMemberType.LegalSupervisor || x.TeamMemberType == TeamMemberType.LegalSecretary) &&
                                                                                x.IsActive == true &&
                                                                                x.teamMemberChangeType == TeamMemberChangeType.Main).ToList();

            var Supervisor = SupervisorAndLegalSecretry.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor);
            var legalSecretry = SupervisorAndLegalSecretry.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSecretary);
            if (legalSecretry == null || Supervisor == null)
                return Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Error(_RefferalResourceLocalizer["SuperVisorNotfound"] ?? "You Cant Make SL low");

            if (CurrentCase.CaseStatus == CaseStatus.Incoming && legalSecretry.CaseMemberProgress == CaseMemberProgress.InProgress)
            {
                legalSecretry.CaseMemberProgress = CaseMemberProgress.Finished;
                Supervisor.CaseMemberProgress = CaseMemberProgress.InProgress;

                CurrentCase.CaseStatus = CaseStatus.PendingTeamFormation;

                SuperVisorAndStydy.Add(legalSecretry);
                SuperVisorAndStydy.Add(Supervisor);


                var history = new History()
                {
                    ToTeamMemberId = Supervisor.Id,
                    Note = null,
                    FromMemberType = TeamMemberType.LegalSecretary,
                    CaseId = CurrentCase.Id,
                    Action = HistoryAction.Passing,
                    TableName = "Case",

                };
                CurrentCase.Histories.Add(history);


            }
            else if (CurrentCase.CaseStatus == CaseStatus.PendingTeamFormation && Supervisor.CaseMemberProgress == CaseMemberProgress.InProgress)
            {
                Supervisor.CaseMemberProgress = CaseMemberProgress.Finished;

                if (study == null)
                    return Result.Error(_RefferalResourceLocalizer["ThereIsNoStudyToReferTo"]);

                study.CaseMemberProgress = CaseMemberProgress.InProgress;

                if (CurrentCase.CaseStages.FirstOrDefault(a => a.CaseStageStatus == CaseStageStatus.Inprogress).LkCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                {
                    CurrentCase.CaseStatus = CaseStatus.UnderFollowUp;
                }
                else
                {
                    CurrentCase.CaseStatus = CaseStatus.UnderPreparation;

                }
                SuperVisorAndStydy.Add(Supervisor);
                SuperVisorAndStydy.Add(study);

                var history = new History()
                {
                    ToTeamMemberId = study.Id,
                    Note = null,
                    FromMemberType = TeamMemberType.LegalSupervisor,
                    CaseId = CurrentCase.Id,
                    Action = HistoryAction.Passing,
                    TableName = "Case",

                };
                CurrentCase.Histories.Add(history);


            }
            else
            {
                return Result.Error(_RefferalResourceLocalizer["ThereIsNoSupervisorOrLegalSecretryInprogressAndCaseStatusMustBeIncomingOrPendingTeamFormation"]);

            }

            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(SuperVisorAndStydy);


            await _unitOfWork.Repository<Case>().UpdateAsync(CurrentCase);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            //var recivers = SuperVisorAndStydy.Select(a => a.UserId.ToString()).ToList();
            //await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.AddReferralFromSupervisorOrlegalSecretry, recivers, CurrentCase.Id, _loggedInUser.ToString()));


            await GetNotificationsDTOsAsync(CurrentCase);

            return Result<AddReferralFromSupervisorOrlegalSecretryResponse>.Success(new AddReferralFromSupervisorOrlegalSecretryResponse(), _RefferalResourceLocalizer["AddSuccessfully"]);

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


        private async Task GetNotificationsDTOsAsync(Case CurrentCase)
        {
            var teammeberUserIds = CurrentCase.CaseTeamMembers.Select(a => new { a.UserId, a.TeamMemberType }).DistinctBy(x => x.UserId).ToList();

            var teammeberUserData = await _userClient.GetUsersByIds(teammeberUserIds.Select(a => a.UserId.ToString()).ToList());

            var teamMembers = teammeberUserIds.Join(teammeberUserData
            .Where(user => Guid.TryParse(user.UserId, out _))
            .Select(user => new
            { UserId = Guid.Parse(user.UserId), User = user }), member => member.UserId, user => user.UserId,
            (member, user) => new
            {
                Name = $" {user.User.FirstName} {user.User.SecondName} {user.User.ThirdName} {user.User.FourthName} ".Trim(),
                Role = member.TeamMemberType
            }).ToList();

            var teamMembersText = string.Join("\n", teamMembers.Select(x => $"{x.Name} - {x.Role}"));

            var partiesText = string.Join("\n", CurrentCase.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant.Name}"));

            var DynamicFields = new List<DynamicFields>(){
              new DynamicFields()
              {
                  FieldTitle = "رقم القضية",
                  FieldValue = CurrentCase.Code  ?? "لا يوجد"
              },
              new DynamicFields()
              {
                  FieldTitle = "اعضاء الفريق",
                  FieldValue = teamMembersText ?? "لا يوجد"
              } ,
               new DynamicFields()
              {
                  FieldTitle = "الاطراف",
                  FieldValue = partiesText   ?? "لا يوجد"
              } ,
              new DynamicFields()
              {
                  FieldTitle = "ملخص موضوع الدعوى",
                  FieldValue = CurrentCase.SummaryOfTheLawsuit  ?? "لا يوجد"
              } ,
               new DynamicFields()
              {
                  FieldTitle = "تاريخ الحدث",
                  FieldValue = CurrentCase.CreatedOn.ToString("dd/MM/yyyy")?? "لا يوجد"
              },
              new DynamicFields()
              {
                  FieldTitle = "وقت الحدث",
                  FieldValue = CurrentCase.CreatedOn.ToString("hh:mm tt")  ?? "لا يوجد"
              }

          };


            if (CurrentCase.IsClaimed==true)
            {
                var sessiondate = CurrentCase.CaseStages.Where(a => a.State != State.Deleted)
                                                .SelectMany(a => a.CaseStageSessions)
                                                .OrderByDescending(a => a.SessionDate)
                                                .Where(a => a.SessionDate > DateTime.Now && a.sessionStatus != SessionStatus.Finished)
                                                .Select(a => a.SessionDate).FirstOrDefault();
                DynamicFields.Add(new DynamicFields()
                {
                    FieldTitle = "موعد الجلسة القادمة",
                    FieldValue = sessiondate.ToString("dd/MM/yyyy hh:mm tt") ?? "لا يوجد"


                });
            }


            var study = teammeberUserIds
                .Where(a => a.TeamMemberType == TeamMemberType.LegalStudy)
                .Select(a => a.UserId.ToString()).FirstOrDefault();

            List<NotificationsDTO> NotificationReqs = new List<NotificationsDTO>();
            var studyNotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = study != null ? new List<string> { study } : new List<string>(),
                ActionType = ActionType.AddNewCase,
                CaseId = CurrentCase.Id,
                TeamMemberType = TeamMemberType.LegalStudy
            };

            Console.WriteLine($"create Notification Study Dto{studyNotificationReq.ToString()}");

            NotificationReqs.Add(studyNotificationReq);

            var participantReceivers = teammeberUserIds.Where(a => a.TeamMemberType == TeamMemberType.LegalCertified || a.TeamMemberType == TeamMemberType.Legalparticipant).Select(a => a.UserId.ToString()).ToList();

            if (participantReceivers.Any())
            {
                NotificationReqs.Add(new NotificationsDTO
                {
                    DynamicFields = DynamicFields,
                    Receivers = participantReceivers,
                    ActionType = ActionType.AddNewCaseForParticipant,
                    CaseId = CurrentCase.Id,
                    TeamMemberType = TeamMemberType.Legalparticipant
                });
            }

            var lRepresntor = teammeberUserIds
                .Where(a => a.TeamMemberType == TeamMemberType.LegalRepresntor)
                .Select(a => a.UserId.ToString()).FirstOrDefault();

            var lRepresntorNotificationReq = new NotificationsDTO()
            {
                DynamicFields = DynamicFields,
                Receivers = lRepresntor != null ? new List<string> { lRepresntor } : new List<string>(),
                ActionType = ActionType.AddNewCaseForRepresentative,
                CaseId = CurrentCase.Id,
                TeamMemberType = TeamMemberType.LegalRepresntor
            };
            Console.WriteLine($"create Notification lRepresntor Dto{lRepresntorNotificationReq.ToString()}");

            NotificationReqs.Add(lRepresntorNotificationReq);

            await _notificationClient.SendDynamicNotifications(NotificationReqs,_loggedInUser);

            //await Task.WhenAll(_notificationClient.SendDynamicNotifications(studyNotificationReq),
            //    _notificationClient.SendDynamicNotifications(NotificationReq2));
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




