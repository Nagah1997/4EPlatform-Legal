using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferralForShare;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.CreatePublicReferralForShare
{
    public class CreatePublicReferralForShareHandler : IRequestHandler<CreatePublicReferralForShareCommand, Result<CreatePublicReferralResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly Guid _loggedInUser;
        private readonly INotificationClient notificationClient;

        public CreatePublicReferralForShareHandler(IUnitOfWork unitOfWork,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IHttpContextAccessor _httpContextAccessor,
                                       INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _ResourceLocalizer = ResourceLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            this.notificationClient = notificationClient;
        }

        /// <summary>
        /// Creates a public referral for a shared case, validating share permissions and notifying involved parties.
        /// </summary>
        public async Task<Result<CreatePublicReferralResponse>> Handle(CreatePublicReferralForShareCommand request, CancellationToken cancellationToken)
        {
            var validation = new CreatePublicReferralDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._createNewsPaperCommentsRequest.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

          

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
