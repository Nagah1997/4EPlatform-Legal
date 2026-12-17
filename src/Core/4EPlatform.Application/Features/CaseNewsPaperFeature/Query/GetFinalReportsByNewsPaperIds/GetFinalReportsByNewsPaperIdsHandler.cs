using _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using AutoMapper.QueryableExtensions;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByNewsPaperIds
{
    public class GetFinalReportsByNewsPaperIdsHandler : IRequestHandler<GetFinalReportsByNewsPaperIdsQuery, Result<GetFinalReportsByCaseIdResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _resourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly IValidator<GetFinalReportsByNewsPaperIdsRequest> _validator;
        private ResponsePagination _ResponsePagination;

        public GetFinalReportsByNewsPaperIdsHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> resourceLocalizer,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            ILookupClient lookUpsServiceProto,
            IValidateUserLevelSecret validateUserLevelSecret,
            ILoginUserValidation loginUserValidation,
            IValidator<GetFinalReportsByNewsPaperIdsRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _resourceLocalizer = resourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            _loginUserValidation = loginUserValidation;
            _validator = validator;
            _ResponsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Retrieves final report newspapers filtered by the provided newspaper IDs.
        /// </summary>
        public async Task<Result<GetFinalReportsByCaseIdResponse>> Handle(GetFinalReportsByNewsPaperIdsQuery query, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(query.GetFinalReportsByNewsPaperIdsRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                return Result<GetFinalReportsByCaseIdResponse>.Error(
                    new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var newspaperIds = query.GetFinalReportsByNewsPaperIdsRequest.NewsPaperIds ?? new System.Collections.Generic.List<Guid>();

            var result = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x =>
                    x.CaseId == query.GetFinalReportsByNewsPaperIdsRequest.CaseId &&
                    x.CaseNewsPaperType == CaseNewsPaperType.FinalReport &&
                    newspaperIds.Contains(x.Id), 
                    query.GetFinalReportsByNewsPaperIdsRequest.PageNumber, 
                    query.GetFinalReportsByNewsPaperIdsRequest.PageSize, ref _ResponsePagination)
                .ProjectTo<GetNewsPaperDtoResponse>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (!result.Any())
            {
                return Result<GetFinalReportsByCaseIdResponse>.Success(new GetFinalReportsByCaseIdResponse(),
                    _resourceLocalizer["RetrievedSuccessfully"]);
            }

            var attachments = result
                .SelectMany(x => x.CaseNewsPaperAttachmentsDto ?? Enumerable.Empty<CaseNewsPaperAttachmentDto>())
                .ToList();

            var secretLevelIds = attachments
                .Where(x => x.LkSecretLevelId.HasValue)
                .Select(x => x.LkSecretLevelId.Value.ToString())
                .Distinct()
                .ToList();

            if (secretLevelIds.Any())
            {
                var secretLevelsData = await _lookUpsServiceProto.GetListOfSecretLevelAsync(secretLevelIds);

                var secretLevelDataDict = secretLevelsData
                    .ToDictionary(x => x.Id, x => x.NameAr);

                foreach (var attachment in attachments)
                {
                    if (attachment.LkSecretLevelId.HasValue &&
                        secretLevelDataDict.TryGetValue(
                            attachment.LkSecretLevelId.Value.ToString(),
                            out var secretLevelName))
                    {
                        attachment.SecretlevelName = secretLevelName;
                    }
                }
            }
            return Result<GetFinalReportsByCaseIdResponse>.Success(
                new GetFinalReportsByCaseIdResponse
                {
                    PageIndex = _ResponsePagination.PageIndex,
                    PageSize = _ResponsePagination.PageSize,
                    TotalItems = _ResponsePagination.TotalItems,
                    TotalPages = _ResponsePagination.TotalPages,
                    DtoResponse = result
                },
                _resourceLocalizer["GetSuccessfully"]);
        }
    }
}
