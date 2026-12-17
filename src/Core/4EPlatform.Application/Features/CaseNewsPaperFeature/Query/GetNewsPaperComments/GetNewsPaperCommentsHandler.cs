using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Comment;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System.Linq.Expressions;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperComments
{
    public class GetNewsPaperCommentsHandler : IRequestHandler<GetNewsPaperCommentsQuery, Result<GetNewsPaperCommentsResponse>>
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
        private ResponsePagination _responsePagination;

        public GetNewsPaperCommentsHandler(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hosting,
            IStringLocalizer<SharedResource> ResourceLocalizer,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            ILookupClient lookUpsServiceProto,
            IValidateUserLevelSecret validateUserLevelSecret,
            ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
            _responsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves the list of comments associated with a specific case newspaper.
        /// </summary>
        public async Task<Result<GetNewsPaperCommentsResponse>> Handle(
            GetNewsPaperCommentsQuery request,
            CancellationToken cancellationToken)
        {
            var validation = new GetNewsPaperCommentRequestDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._createNewsPaperCommentsRequest);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var newsPaperId = request._createNewsPaperCommentsRequest.NewsPaperId;
            var commentType = request._createNewsPaperCommentsRequest.commentType;

            var isLoggedInUserTeamMember = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(a =>
                    a.Id == newsPaperId &&
                    a.Case.CaseTeamMembers.Any(m => m.UserId == _loggedInUser))
                .AnyAsync();

            if (!isLoggedInUserTeamMember)
            {
                var caseId = await _unitOfWork.Repository<CaseNewsPaper>()
                    .GetAllAsNoTracking(a => a.Id == newsPaperId)
                    .Select(a => a.CaseId)
                    .FirstOrDefaultAsync();

                if (caseId == null)
                    return Result<GetNewsPaperCommentsResponse>.Success(new GetNewsPaperCommentsResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

                await _validateUserLevelSecret.CheckSecretLevel(caseId.Value);
            }

            var search = request._createNewsPaperCommentsRequest.Search?.ToLower();

            Expression<Func<CaseNewsPaperComment, bool>> filter = a =>
                a.CaseNewsPaperId == newsPaperId &&
                (string.IsNullOrWhiteSpace(search)||a.Comment.ToLower().Contains(search)) &&
                a.CommentType == commentType &&
                (
                    a.CreatedBy == _loggedInUser ||
                    a.CommentMentions.Any(m =>
                        m.CaseTeamMember.UserId == _loggedInUser) ||
                    !a.CommentMentions.Any()
                );

            IQueryable<CaseNewsPaperComment> query =
                _unitOfWork.Repository<CaseNewsPaperComment>()
                .GetAllAsNoTracking(
                    filter,
                    request._createNewsPaperCommentsRequest.ReferalPageNumber,
                    request._createNewsPaperCommentsRequest.ReferalPageSize,
                    ref _responsePagination);

            var comments = await query
                .Select(a => new GetNewsPaperCommentResponseDto
                {
                    Id = a.Id,
                    preversionName = a.name,
                    Comment = a.Comment,
                    CreatedOn = a.CreatedOn,
                    CreatedUserId = a.CreatedBy,
                    CommentPreviosType = a.CommentPreviosType,
                    CommentType = a.CommentType,
                    toUserData = a.CommentMentions.Select(m => new ToUserDataDto
                    {
                        ToUserID = m.CaseTeamMember.UserId,
                    }).ToList(),
                })
                .ToListAsync();

            if (!comments.Any())
                return Result.Success(new GetNewsPaperCommentsResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

            var userIds = comments
                .Select(a => a.CreatedUserId.ToString())
                .Union(comments.SelectMany(a =>
                    a.toUserData
                     .Where(m => m.ToUserID.HasValue)
                     .Select(m => m.ToUserID.Value.ToString())))
                .Distinct()
                .ToList();

            var users = await _userClient.GetUsersByIds(userIds);

            var userDictionary = users.ToDictionary(
                a => a.UserId.ToLower(),
                a => a);

            foreach (var comment in comments)
            {
                if (userDictionary.TryGetValue(
                    comment.CreatedUserId.ToString().ToLower(),
                    out var user))
                {
                    comment.CreatedUserName = $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}";
                    comment.CreatedUserProfilePicture = user.ImgUrl;
                }

                foreach (var toUser in comment.toUserData)
                {
                    if (toUser.ToUserID.HasValue &&
                        userDictionary.TryGetValue(
                            toUser.ToUserID.Value.ToString().ToLower(),
                            out var toUserData))
                    {
                        toUser.ToUserName = $"{toUserData.FirstName} {toUserData.SecondName} {toUserData.ThirdName} {toUserData.FourthName}";
                        toUser.ToUserProfilePicture = toUserData.ImgUrl;
                    }
                }
            }

            return Result<GetNewsPaperCommentsResponse>.Success(
                new GetNewsPaperCommentsResponse
                {
                    Comments = comments,
                    ResponsePagination = _responsePagination
                },
                _ResourceLocalizer["GetSuccessfully"]);
        }
    }
}
