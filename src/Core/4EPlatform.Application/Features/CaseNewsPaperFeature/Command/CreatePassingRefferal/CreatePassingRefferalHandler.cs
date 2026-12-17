using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePassingRefferal
{
    public class CreatePassingRefferalHandler : IRequestHandler<CreatePassingRefferalCommand, Result<CreatePassingRefferalResponse>>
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
        private readonly INotificationClient notificationClient;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        public CreatePassingRefferalHandler(IUnitOfWork unitOfWork,
                                  IWebHostEnvironment hosting,
                                  IStringLocalizer<SharedResource> ResourceLocalizer,
                                  IMapper mapper,
                                  IHttpContextAccessor _httpContextAccessor,
                                  IUserClient userClient,
                                  ILookupClient lookUpsServiceProto,
                                  IValidateUserLevelSecret validateUserLevelSecret,
                                  ILoginUserValidation loginUserValidation,
                                  INotificationClient notificationClient,
                                  ITeamMemberRefeeral teamMemberReferral)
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
            this.notificationClient = notificationClient;
            _teamMemberReferral = teamMemberReferral;
        }
        /// <summary>
        /// Creates a passing referral record for a case newspaper, updating the workflow state and notifying the relevant team members.
        /// </summary>
        public async Task<Result<CreatePassingRefferalResponse>> Handle(CreatePassingRefferalCommand request, CancellationToken cancellationToken)
        {
            var validation = new AddNewsPaperReferralNoteDTOValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request.request.addNewsPaperReferralNoteDTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var CaseID = await _unitOfWork.Repository<CaseNewsPaper>()
                                                        .GetAllAsNoTracking(a => a.Id == request.request.addNewsPaperReferralNoteDTO.NewsPaperId &&
                                                                                 a.Case.CaseTeamMembers.Any(t => t.UserId == _loggedInUser))
                                                        .Select(a => a.Case.Id).FirstOrDefaultAsync();

            if (CaseID == null)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));

            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(CaseID);


            if (request.request.addNewsPaperReferralNoteDTO.ToUserIds != null && request.request.addNewsPaperReferralNoteDTO.ToUserIds.Count > 0)
            {
                var NewsPaperNotes = new List<CaseReferral>();
                foreach (var item in request.request.addNewsPaperReferralNoteDTO.ToUserIds)
                {
                    var referralNote = new CaseReferral()
                    {
                        CaseNewsPaperID = request.request.addNewsPaperReferralNoteDTO.NewsPaperId,
                        Note = request.request.addNewsPaperReferralNoteDTO.Note,
                        UserId = item,
                        MemberAction = MemberAction.Passing,
                        CaseId = CaseID,
                        FreomTeammemberType = CurentMemberReferral,
                        CreatedBy = _loggedInUser,
                        CreatedOn = DateTime.Now,
                    };
                    NewsPaperNotes.Add(referralNote);
                }
                await _unitOfWork.Repository<CaseReferral>().AddRangeAsync(NewsPaperNotes);

                var TargetUsers = NewsPaperNotes.Select(a => a.UserId.ToString()).ToList();
                await notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.CreatePassingReferralInNewspaper, TargetUsers, request.request.addNewsPaperReferralNoteDTO.NewsPaperId, _loggedInUser.ToString()));

            }
            else
            {
                var referralNote = new CaseReferral()
                {
                    CaseNewsPaperID = request.request.addNewsPaperReferralNoteDTO.NewsPaperId,
                    Note = request.request.addNewsPaperReferralNoteDTO.Note,
                    MemberAction = MemberAction.Passing,
                    CaseId = CaseID,
                    FreomTeammemberType = CurentMemberReferral,

                };
                await _unitOfWork.Repository<CaseReferral>().AddAsync(referralNote);

            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<CreatePassingRefferalResponse>.Success(new CreatePassingRefferalResponse { }, _ResourceLocalizer["CreatedSuccessfully"]);

        }
    }
}
