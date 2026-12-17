using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperById
{
    public class GetNewsPaperByIdHandler : IRequestHandler<GetNewsPaperByIdQuery, Result<GetNewsPaperByIdResponse>>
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

        public GetNewsPaperByIdHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation)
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
        }

        /// <summary>
        /// Retrieves the full details of a specific case newspaper by its ID, including attachments, comments, and team member data.
        /// </summary>
        public async Task<Result<GetNewsPaperByIdResponse>> Handle(GetNewsPaperByIdQuery query, CancellationToken cancellationToken)
        {

            var validation = new GetNewsPaperByIdValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(query.Request.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));



            var IsUserValid = _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.Id == query.Request.Dto.NewsPaperId)
                .Any(a => a.Case.CaseTeamMembers.Any(a => a.UserId == _loggedInUser));

            if (!IsUserValid)
            {
                var caseId = await _unitOfWork.Repository<CaseNewsPaper>()
                    .GetAllAsNoTracking(x => x.Id == query.Request.Dto.NewsPaperId)
                    .Select(x => x.CaseId)
                    .FirstOrDefaultAsync();

                if (caseId == Guid.Empty)
                {
                    return Result<GetNewsPaperByIdResponse>.Error(_ResourceLocalizer["NewsPaperNotFound"]);
                }

                await _validateUserLevelSecret.CheckSecretLevel(caseId.Value);
            }

            var NewsPaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.Id == query.Request.Dto.NewsPaperId)
                .FirstOrDefaultAsync();

            if (NewsPaper == null)
            {
                return Result<GetNewsPaperByIdResponse>.Error(_ResourceLocalizer["NewsPaperNotFound"]);
            }

            var newsPaperDto = _mapper.Map<GetNewsPaperDtoResponse>(NewsPaper);

            var createdByUser = await _userClient.GetUsersByIds(new List<string> { NewsPaper.CreatedBy.ToString() });
            newsPaperDto.CreatedByFullName = $"{createdByUser.FirstOrDefault()?.FirstName} {createdByUser.FirstOrDefault()?.SecondName} {createdByUser.FirstOrDefault()?.ThirdName} {createdByUser.FirstOrDefault()?.FourthName}";
            newsPaperDto.ImgUrl = createdByUser.FirstOrDefault()?.ImgUrl;
            var teamMember = NewsPaper?.Case?.CaseTeamMembers.FirstOrDefault(x => x.UserId == NewsPaper.CreatedBy);

            if (teamMember != null)
            {
                newsPaperDto.CreatedByRole = teamMember.TeamMemberType;
            }

            var secretLevelIds = newsPaperDto.CaseNewsPaperAttachmentsDto
                .Where(x => x.LkSecretLevelId != null)
                .Select(x => x.LkSecretLevelId.Value.ToString())
                .Distinct()
                .ToList();

            if (secretLevelIds.Count > 0)
            {
                var secretLevelsData = await _lookUpsServiceProto.GetListOfSecretLevelAsync(secretLevelIds);
                var secretLevelDataDict = secretLevelsData.ToDictionary(x => x.Id, x => x.NameAr);


                foreach (var attachment in newsPaperDto.CaseNewsPaperAttachmentsDto)
                {
                    if (attachment.LkSecretLevelId.HasValue && secretLevelDataDict.TryGetValue(attachment.LkSecretLevelId.Value.ToString(), out var secretLevelName))
                    {
                        attachment.SecretlevelName = secretLevelName;
                    }
                }
            }

            return Result<GetNewsPaperByIdResponse>.Success(new GetNewsPaperByIdResponse
            {
                DtoResponse = newsPaperDto
            }, _ResourceLocalizer["GetSuccessfully"]);

        }
    }
}
