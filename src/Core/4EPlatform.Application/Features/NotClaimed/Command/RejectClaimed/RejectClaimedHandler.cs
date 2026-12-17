using _4EPlatform.Application.Features.NotClaimed.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using Azure.Core;
using UploadHelper.Helpers;
namespace _4EPlatform.Application.Features.NotClaimed.Command.RejectClaimed
{
    public class RejectClaimedHandler : IRequestHandler<RejectClaimedCommand, Result<RejectClaimedResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;
        private readonly ITeamMemberRefeeral teamMemberRefeeral;
        public RejectClaimedHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation,
                                       INotificationClient notificationClient,
                                       ITeamMemberRefeeral teamMemberRefeeral)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
            this.teamMemberRefeeral = teamMemberRefeeral;
        }

        /// <summary>
        /// Rejects a claimed case, updating its status and notifying the relevant parties.
        /// </summary>
        public async Task<Result<RejectClaimedResponse>> Handle(RejectClaimedCommand command, CancellationToken cancellationToken)
        {
            var validation = new RejectClaimedDTOValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(command._request);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var LastCaseStage = await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                                                 .GetAllAsTracking(a => a.Id == command._request.CaseStageID && a.IsExecution == true)
                                                 .FirstOrDefaultAsync();

            if (LastCaseStage == null || LastCaseStage.LKPleadingStage.pleadingType != pleadingType.SubmittingAPerformanceClaim)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["CaseStageNotFound"] }));

            var studier = LastCaseStage.Case?.CaseTeamMembers.Where(a =>a.State != State.Deleted && a.TeamMemberType == TeamMemberType.LegalStudy && a.IsActive == true 
                && a.teamMemberChangeType == TeamMemberChangeType.Main && (a.StageTeamMemberType == StageTeamMemberType.Execution || a.StageTeamMemberType == StageTeamMemberType.All)).FirstOrDefault();


            if (LastCaseStage.IsClaimed == true)
            {
                if (studier != null)
                {
                    studier.CaseMemberProgress = CaseMemberProgress.InProgress;
                    await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseTeamMember>().UpdateAsync(studier);

                }
            }
            

                var NewReferralNote = new CaseReferral
                {
                    Note = command._request.Note,
                    CaseNewsPaperID = null,
                    TeamMemberType = null,
                    UserId = null,
                    CaseId = LastCaseStage.CaseId.Value,
                    MemberAction = MemberAction.Referral,
                    FreomTeammemberType = await teamMemberRefeeral.GetRoleForLogiinUser(LastCaseStage.CaseId.Value),
                    CreatedBy = _loggedInUser,
                    CreatedOn = DateTime.Now,

                };
            await _unitOfWork.Repository<CaseReferral>().AddAsync(NewReferralNote);

            LastCaseStage.CaseStageStatus = CaseStageStatus.Finished;
            LastCaseStage.FinishedDate = DateTime.Now;

            await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>().UpdateAsync(LastCaseStage);

            var PladingStage = _unitOfWork.Repository<PleadingStage>()
                                             .GetAllAsNoTracking(a => a.pleadingType == pleadingType.JudicialEnforcement)
                                             .FirstOrDefault();
            if (PladingStage == null)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["PleadingStageNotFound"] }));
            // Check whether a pleading stage exists or not (if not: set status to "Under Follow-Up").
            var stage =  _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>()
                                                 .GetAllAsTracking(a => a.CaseId == LastCaseStage.CaseId && a.IsExecution == false
                                                 && a.CaseStageStatus == CaseStageStatus.Inprogress)
                                                 .Any();

            if(stage)
            {
                LastCaseStage.Case.CaseStatus = CaseStatus.UnderFollowUp;

            }
            var code = CodeGeneratorHelper.GenerateCode();


            var NewCaseStage = new _4EPlatform.Domain.Models.CaseModels.CaseStage
            {
                CaseNumber = code,
                CaseId = LastCaseStage.CaseId,

                CaseStageStatus = CaseStageStatus.Inprogress,

                Index = LastCaseStage.Index + 1,

                IsExecution = LastCaseStage.IsExecution,

                ParentCaseStageId = null,

                CaseStageType = CaseStageType.Main,

                LKPleadingStageId = PladingStage.Id,

                LkCaseStatusId = LastCaseStage.LkCaseStatusId,

                IsClaimed = LastCaseStage.IsClaimed,
            };

            await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>().AddAsync(NewCaseStage);
            await _unitOfWork.SaveChangesAsync();

            if (!LastCaseStage.IsClaimed)
            {
                if (command._request.RivalAttachment == null)
                    return Result.NotFound( _ResourceLocalizer["RivalAttachmentRequired"]);


                var filePath = await Upload.UploadFileSmartAsync(command._request.RivalAttachment, _hosting, "CaseStageDocs");
                var RivalNewspaper = new CaseNewsPaper
                {
                    CaseStageId = NewCaseStage.Id,
                    FilePath = filePath,
                    Name = command._request.RivalAttachment.FileName,
                    SourceType = SourceType.Rival,
                    CaseId = LastCaseStage.CaseId,
                    CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                    CaseStatus = CaseStatus.UnderStudy,
                    CaseTeamMemberId = studier?.Id
                };
                await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(RivalNewspaper);
            }

            var NewCaseStageExecution = new CaseStageExecution()
            {
                CaseStageId = NewCaseStage.Id,
                IsExecution = false,
            };
            await _unitOfWork.Repository<CaseStageExecution>().AddAsync(NewCaseStageExecution);


            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var TeamMembers = LastCaseStage.Case.CaseTeamMembers.Select(a => a.UserId.ToString()).ToList();

            if (TeamMembers.Any())
            {
                await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.RejectClaimed, TeamMembers, NewCaseStage.Id, _loggedInUser.ToString()));
            }


            return Result<RejectClaimedResponse>.Success(new RejectClaimedResponse { }, _ResourceLocalizer["CreatedSuccessfully"]);
        }
    }
}
