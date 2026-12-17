using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments
{
    public class CreateNewsPaperCommentsHandler : IRequestHandler<CreateNewsPaperCommentsCommand, Result<CreateNewsPaperCommentsResponse>>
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
        public CreateNewsPaperCommentsHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation,
                                       INotificationClient _notificationClient)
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
            notificationClient = _notificationClient;
        }

        /// <summary>
        /// Adds a comment to an existing case newspaper, verifying the user's access rights and case team membership.
        /// </summary>
        public async Task<Result<CreateNewsPaperCommentsResponse>> Handle(CreateNewsPaperCommentsCommand request, CancellationToken cancellationToken)
        {

            var validation = new CreateNewsPaperCommentRequestValidation(_ResourceLocalizer);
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
                                    CaseTeamMemberId = x.Id
                                }).ToList();

                var comment = new CaseNewsPaperComment
                {
                    Comment = request._createNewsPaperCommentsRequest.Dto.Comment,
                    CaseNewsPaperId = request._createNewsPaperCommentsRequest.Dto.NewsPaperId,
                    CommentType = CommentType.Comment,
                    CommentPreviosType = CommentPreviosType.NoAction,
                    CommentMentions = mentionUsers
                };
                var recivers = caseTeamMembers.Select(x => x.UserId.ToString()).ToList();
                await notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.CommentMention, recivers, comment.Id, _loggedInUser.ToString()));

                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(comment);
            }
            else
            {
                var comment = new CaseNewsPaperComment
                {
                    Comment = request._createNewsPaperCommentsRequest.Dto.Comment,
                    CaseNewsPaperId = request._createNewsPaperCommentsRequest.Dto.NewsPaperId,
                    CommentType = CommentType.Comment,
                    CommentPreviosType = CommentPreviosType.NoAction,
                };

                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(comment);
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();



            return Result<CreateNewsPaperCommentsResponse>.Success(new CreateNewsPaperCommentsResponse { }, _ResourceLocalizer["CreatedSuccessfully"]);
        }
    }
}
