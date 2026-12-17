using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperComments;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateNewsPaperCommentsForShare;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.CreateNewsPaperCommentsForShare
{
    public class CreateNewsPaperCommentsForShareHandler : IRequestHandler<CreateNewsPaperCommentsForShareCommand, Result<CreateNewsPaperCommentsResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly Guid _loggedInUser;
        private readonly INotificationClient notificationClient;
        public CreateNewsPaperCommentsForShareHandler(IUnitOfWork unitOfWork,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IHttpContextAccessor _httpContextAccessor,
                                       INotificationClient _notificationClient)
        {
            _unitOfWork = unitOfWork;
            _ResourceLocalizer = ResourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
          
            notificationClient = _notificationClient;
        }

        /// <summary>
        /// Adds a comment to a shared case newspaper, validating the shared access permissions of the logged-in user.
        /// </summary>
        public async Task<Result<CreateNewsPaperCommentsResponse>> Handle(CreateNewsPaperCommentsForShareCommand request, CancellationToken cancellationToken)
        {

            var validation = new CreateNewsPaperCommentRequestValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._createNewsPaperCommentsRequest.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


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
