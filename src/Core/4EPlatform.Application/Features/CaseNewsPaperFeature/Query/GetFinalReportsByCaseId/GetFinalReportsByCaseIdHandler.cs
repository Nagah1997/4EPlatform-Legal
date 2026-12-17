using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using AutoMapper.QueryableExtensions;
using Azure.Core;
using FluentValidation;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetFinalReportsByCaseId
{
    public class GetFinalReportsByCaseIdHandler : IRequestHandler<GetFinalReportsByCaseIdQuery, Result<GetFinalReportsByCaseIdResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _resourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation _loginUserValidation;
        private readonly IValidator<GetFinalReportsByCaseIdRequest> _validator;
        private ResponsePagination _ResponsePagination;

        public GetFinalReportsByCaseIdHandler(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hosting,
            IStringLocalizer<SharedResource> resourceLocalizer,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            ILookupClient lookUpsServiceProto,
            IValidateUserLevelSecret validateUserLevelSecret,
            ILoginUserValidation loginUserValidation,
            IValidator<GetFinalReportsByCaseIdRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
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
        /// Retrieves all final report newspapers associated with a specific case ID.
        /// </summary>
        public async Task<Result<GetFinalReportsByCaseIdResponse>> Handle(GetFinalReportsByCaseIdQuery query, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Retrieves all final reports associated with a specific case.
            /// These reports contain the final legal documentation and attachments
            /// related to the case.
            /// </summary>
            /// <param name="caseId">The unique identifier of the case.</param>
            /// <returns>
            /// A result containing a list of final reports with their attachments
            /// and related metadata.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to access the case.
            /// </exception>
            /// 
            var validationResult = await _validator.ValidateAsync(query.GetFinalReportsByCaseIdRequest, cancellationToken);

            if (!validationResult.IsValid)
            {
                return Result<GetFinalReportsByCaseIdResponse>.Error(
                    new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x =>
                    x.CaseId == query.GetFinalReportsByCaseIdRequest.CaseId &&
                    x.CaseNewsPaperType == CaseNewsPaperType.FinalReport, query.GetFinalReportsByCaseIdRequest.PageNumber, query.GetFinalReportsByCaseIdRequest.PageSize, ref _ResponsePagination)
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
