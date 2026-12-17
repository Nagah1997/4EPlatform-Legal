using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.Referral.Query.GetReferralNotes
{
    /// <summary>
    /// Handler for processing <see cref="GetReferralNotesQuery"/> to retrieve paginated referral notes for a case.
    /// </summary>
    public class GetReferralNotesHandler : IRequestHandler<GetReferralNotesQuery, Result<GetReferralNotesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation _loginUserValidation;
        public ResponsePagination _ResponsePagination;

        public GetReferralNotesHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            IValidateUserLevelSecret validateUserLevelSecret,
            ILoginUserValidation loginUserValidation)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _userClient = userClient;
            _validateUserLevelSecret = validateUserLevelSecret;
            _loginUserValidation = loginUserValidation;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Handles retrieving all referral notes for a given case.
        /// Validates the request, checks team membership and secret level access,
        /// fetches referral notes filtered by the logged-in user's permissions,
        /// and enriches the result with user details retrieved from the gRPC user client.
        /// </summary>
        /// <param name="query">The query containing the request with the target CaseId.</param>
        /// <param name="cancellationToken">Token to cancel the async operation.</param>
        /// <returns>
        /// Returns a successful result with the list of referral notes and user details,
        /// or an error result if validation fails or the user lacks access permission.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when required dependencies such as unit of work or user client are null.
        /// </exception>
        public async Task<Result<GetReferralNotesResponse>> Handle(GetReferralNotesQuery query, CancellationToken cancellationToken)
        {
            var validation = new Validator.GetReferralNotesValidator(_unitOfWork, _sharedLocalizer);
            var validationResult = await validation.ValidateAsync(query, cancellationToken);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var TeamMember = _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(_loginUserValidation.IsLoginUserInTeamMebmer(query.Request.CaseId))
                .FirstOrDefault();

            if (TeamMember == null)
                await _validateUserLevelSecret.CheckSecretLevel(query.Request.CaseId);

            var ReferralNotes = _unitOfWork.Repository<CaseReferral>()
                .GetAllAsNoTracking(x => x.CaseId == query.Request.CaseId
                    && (x.UserId == _loggedInUser || x.CreatedBy == _loggedInUser
                        || (TeamMember != null && x.TeamMemberType == TeamMember.TeamMemberType)
                        || (x.UserId == null && x.TeamMemberType == null)),
                    query.Request.PageNumber, query.Request.PageSize, ref _ResponsePagination)
                .ToList();

            var caseTeamMembers = _unitOfWork.Repository<CaseTeamMember>()
                .GetAllAsNoTracking(x => x.CaseId == query.Request.CaseId
                    && x.teamMemberChangeType == TeamMemberChangeType.Main
                    && x.IsActive)
                .ToList();

            var userIds = ReferralNotes
                .SelectMany(x => new[] { x.CreatedBy.ToString(), x.UserId?.ToString() })
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();

            var teamMemberUserIds = caseTeamMembers
                .Where(m => m.UserId.HasValue)
                .Select(m => m.UserId!.Value.ToString())
                .ToList();

            userIds = userIds.Union(teamMemberUserIds).Distinct().ToList();

            var users = await _userClient.GetUsersByIds(userIds);

            var usersDict = users.ToDictionary(x =>
            {
                Guid.TryParse(x.UserId, out var uid);
                return uid;
            }, x => x);

            var ReferralNotesResult = ReferralNotes.Select(x =>
            {
                usersDict.TryGetValue(x.CreatedBy, out var fromUser);

                ResponseGetUserById? toUser = null;
                if (x.UserId.HasValue)
                {
                    usersDict.TryGetValue(x.UserId.Value, out toUser);
                }
                else if (x.TeamMemberType.HasValue)
                {
                    var matchedMember = caseTeamMembers
                        .FirstOrDefault(m => m.TeamMemberType == x.TeamMemberType);

                    if (matchedMember?.UserId != null)
                        usersDict.TryGetValue(matchedMember.UserId.Value, out toUser);
                }

                return new GetReferralNotesResponseDTO
                {
                    Id = x.Id,

                    FromUserId = x.CreatedBy,
                    FromUserName = fromUser != null
                        ? $"{fromUser.FirstName} {fromUser.SecondName} {fromUser.ThirdName} {fromUser.FourthName}"
                        : "",
                    FromUserImage = fromUser?.ImgUrl ?? "no Photo",
                    FromUserRole = x.FreomTeammemberType.ToString(),

                    ToUserId = toUser != null && Guid.TryParse(toUser.UserId, out var toGuid)
                        ? toGuid
                        : Guid.Empty,
                    ToUserName = toUser != null
                        ? $"{toUser.FirstName} {toUser.SecondName} {toUser.ThirdName} {toUser.FourthName}"
                        : "",
                    ToUserImage = toUser?.ImgUrl ?? "no Photo",
                    ToUserRole = x.TeamMemberType != null
                        ? _sharedLocalizer[x.TeamMemberType.ToString()]
                        : _sharedLocalizer["AllTeamMember"],

                    Note = x.Note,
                    MemberAction = x.MemberAction,
                    CreatedAt = x.CreatedOn
                };
            }).ToList();

            var response = new GetReferralNotesResponse()
            {
                ReferralNotes = ReferralNotesResult,
                PageSize = query.Request.PageSize,
                PageIndex = query.Request.PageNumber,
                TotalItems = _ResponsePagination.TotalItems,
                TotalPages = _ResponsePagination.TotalPages
            };

            return Result<GetReferralNotesResponse>
                .Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}