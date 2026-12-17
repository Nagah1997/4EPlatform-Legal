using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral
{
    public class CreatePublicReferralHandler : IRequestHandler<CreatePublicReferralCommand, Result<CreatePublicReferralResponse>>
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

        public CreatePublicReferralHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation,
                                       INotificationClient notificationClient)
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
        }

        /// <summary>
        /// Creates a public referral record for a case, linking it to the appropriate team members and triggering notifications.
        /// </summary>
        public async Task<Result<CreatePublicReferralResponse>> Handle(CreatePublicReferralCommand request, CancellationToken cancellationToken)
        {
            var validation = new CreatePublicReferralDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._createNewsPaperCommentsRequest.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var IsLogedInUserTeamMember = await _unitOfWork.Repository<CaseNewsPaper>()
                                                        .GetAllAsNoTracking(a => a.Id == request._createNewsPaperCommentsRequest.Dto.NewsPaperId &&
                                                                                 a.Case.CaseTeamMembers.Any(t => t.UserId == _loggedInUser))
                                                        .AnyAsync();

            if (!IsLogedInUserTeamMember)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["UserNotAuthorized"] }));


            List<CommentMention> mentionUsers = new List<CommentMention>();
            var comment = new CaseNewsPaperComment();

            if (request._createNewsPaperCommentsRequest.Dto.UserIds != null &&
                request._createNewsPaperCommentsRequest.Dto.UserIds.Count > 0)
            {
                var mentionedUserIds = request._createNewsPaperCommentsRequest.Dto.UserIds.Distinct().ToList();

                var caseTeamMembers = await _unitOfWork.Repository<CaseTeamMember>()
                    .GetAllAsNoTracking(x =>
                        mentionedUserIds.Contains(x.UserId.Value) &&
                        x.Case.CaseNewsPapers.Any(a => a.Id == request._createNewsPaperCommentsRequest.Dto.NewsPaperId)
                    )
                    .ToListAsync();

                var foundUserIds = caseTeamMembers.Where(x => x.UserId.HasValue).Select(x => x.UserId.Value).ToList();

                if (!mentionedUserIds.All(id => foundUserIds.Contains(id)))
                    return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["MentionUserNotInCaseTeam"] }));

                mentionUsers = caseTeamMembers
                                .Select(x => new CommentMention
                                {
                                    CaseTeamMemberId = x.Id,
                                }).ToList();


                comment.Comment = request._createNewsPaperCommentsRequest.Dto.Comment;
                comment.CaseNewsPaperId = request._createNewsPaperCommentsRequest.Dto.NewsPaperId;
                comment.CommentType = CommentType.PublicNote;
                comment.CommentPreviosType = CommentPreviosType.NoAction;
                comment.CommentMentions = mentionUsers;

                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(comment);

                var recivers = caseTeamMembers.Select(x => x.UserId.ToString()).ToList();
                await notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.CreatePublicReferralInNewspaper, recivers, comment.Id, _loggedInUser.ToString()));


            }
            else
            {
                comment.Comment = request._createNewsPaperCommentsRequest.Dto.Comment;
                comment.CaseNewsPaperId = request._createNewsPaperCommentsRequest.Dto.NewsPaperId;
                comment.CommentType = CommentType.PublicNote;
                comment.CommentPreviosType = CommentPreviosType.NoAction;

                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(comment);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();



            return Result<CreatePublicReferralResponse>.Success(new CreatePublicReferralResponse { id = comment.Id.ToString() }, _ResourceLocalizer["CreatedSuccessfully"]);
        }
    }
}
