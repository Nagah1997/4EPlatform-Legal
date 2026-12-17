using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Refferal;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperRefferal
{
    public class GetNewsPaperRefferalHandler : IRequestHandler<GetNewsPaperRefferalQuery, Result<GetNewsPaperRefferalResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation _loginUserValidation;
        private ResponsePagination _responsePagination;

        public GetNewsPaperRefferalHandler(
                                       IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidatio)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            _loginUserValidation = loginUserValidatio;
            _responsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves the referral newspaper details associated with a specific case newspaper.
        /// </summary>
        public async Task<Result<GetNewsPaperRefferalResponse>> Handle(GetNewsPaperRefferalQuery request, CancellationToken cancellationToken)
        {

            var validation = new GetNewsPapperReferralDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._request);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var IsLogedInUserTeamMember = await _unitOfWork.Repository<CaseNewsPaper>()
                  .GetAllAsNoTracking(a => a.Id == request._request.NewsPaperId &&
                                           a.Case.CaseTeamMembers.Any(a => a.UserId == _loggedInUser))
                  .AnyAsync();

            if (!IsLogedInUserTeamMember)
            {
                var caseId = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsNoTracking(a => a.Id == request._request.NewsPaperId)
                    .Select(a => a.CaseId)
                    .FirstOrDefaultAsync();
                if (caseId == null)
                    return Result<GetNewsPaperRefferalResponse>.Success(new GetNewsPaperRefferalResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

                await _validateUserLevelSecret.CheckSecretLevel(caseId.Value);
            }

            var ReferralNotes = _unitOfWork.Repository<CaseReferral>().GetAllAsNoTracking(x => x.CaseNewsPaperID == request._request.NewsPaperId//teamtype logeduser
                                                                                               && (x.UserId == _loggedInUser || x.CreatedBy == _loggedInUser || x.UserId == null && x.TeamMemberType == null
                                                                                               && x.MemberAction != MemberAction.Referral),
                                                                                               request._request.ReferalPageNumber,
                                                                                               request._request.ReferalPageSize,
                                                                                               ref _responsePagination).ToList();
            if (ReferralNotes == null)
                return Result<GetNewsPaperRefferalResponse>.Success(new GetNewsPaperRefferalResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

            var userIds = ReferralNotes.SelectMany(x => new[] { x.CreatedBy.ToString(), x.UserId.HasValue ? x.UserId.Value.ToString() : null })
                                       .Where(x => !string.IsNullOrWhiteSpace(x))
                                       .Distinct()
                                       .ToList();

            var users = await _userClient.GetUsersByIds(userIds);

            var usersDict = users.ToDictionary(x => x.UserId.ToString().ToLower(), x => x);

            var ReferralNotesresult = ReferralNotes.Select(x =>
            {
                usersDict.TryGetValue(x.CreatedBy.ToString().ToLower(), out var fromUser);

                usersDict.TryGetValue(
                    x.UserId.HasValue ? x.UserId.Value.ToString().ToLower() : "",
                    out var toUser
                );

                return new NewsPaperRefferalReturnDto
                {
                    ReferralId = x.Id,

                    CreatedById = x.CreatedBy,
                    CreatedByName = fromUser != null
                        ? $"{fromUser.UserName}"
                        : "Unknown User",

                    CreatedByImageUrl = fromUser?.ImgUrl ?? "no Photo",
                    CreatedByJobTitle = x.TeamMemberType?.ToString() ?? "NotATeam",

                    ToUserId = x.UserId ?? Guid.Empty,
                    ToUserName = toUser != null
                        ? $"{toUser.UserName} "
                        : "AllTeamMember",

                    ToUserImageUrl = toUser?.ImgUrl ?? "no Photo",
                    ToUserJobTitle = x.TeamMemberType?.ToString() ?? "AllTeamMember",

                    ReferalContent = x.Note,
                    MemberAction = x.MemberAction,
                    CreatedAt = x.CreatedOn
                };
            }).ToList();


            return Result<GetNewsPaperRefferalResponse>.Success(new GetNewsPaperRefferalResponse
            {
                GetNewsPaperRefferalReturnDto = ReferralNotesresult,
                ResponsePagination = _responsePagination
            }
               ,
             _ResourceLocalizer["GetSuccessfully"]);

        }
    }
}
