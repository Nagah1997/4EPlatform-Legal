using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Defence;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.Defense;
using _4EPlatform.Application.Proto.LegalDefense;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System.Net;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperDefence
{
    public class GetNewsPaperDefenceHandler : IRequestHandler<GetNewsPaperDefenceQuery, Result<GetNewsPaperDefenceResponse>>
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
        private readonly IDefenseClient defenseClient;

        private static string StripHtml(string htmlString)
        {
            if (string.IsNullOrWhiteSpace(htmlString))
                return htmlString;

            var plainText = Regex.Replace(htmlString, "<.*?>", string.Empty);
            return WebUtility.HtmlDecode(plainText);
        }

        public GetNewsPaperDefenceHandler(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation,
                                       IDefenseClient defenseClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor); ;
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
            _responsePagination = new ResponsePagination();
            this.defenseClient = defenseClient;
        }

        /// <summary>
        /// Retrieves the defense newspaper associated with a specific case.
        /// </summary>
        public async Task<Result<GetNewsPaperDefenceResponse>> Handle(GetNewsPaperDefenceQuery request, CancellationToken cancellationToken)
        {
            var validation = new RequestNewsPaperDefenceDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request.Request.Dto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var IsLogedInUserTeamMember = await _unitOfWork.Repository<CaseNewsPaper>()
                  .GetAllAsNoTracking(a => a.Id == request.Request.Dto.NewsPaperId &&
                                           a.Case.CaseTeamMembers.Any(a => a.UserId == _loggedInUser))
                  .AnyAsync();
            if (!IsLogedInUserTeamMember)
            {
                var caseId = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsNoTracking(a => a.Id == request.Request.Dto.NewsPaperId)
                    .Select(a => a.CaseId)
                    .FirstOrDefaultAsync();
                if (caseId == null)
                    return Result<GetNewsPaperDefenceResponse>.Success(new GetNewsPaperDefenceResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

                await _validateUserLevelSecret.CheckSecretLevel(caseId.Value);
            }
            var HaveDefence = await _unitOfWork.Repository<CaseNewsPaperDefense>()
                .GetAllAsNoTracking(a => a.CaseNewsPaperId == request.Request.Dto.NewsPaperId)
                .AnyAsync();
            if (!HaveDefence)
            {
                return Result<GetNewsPaperDefenceResponse>.Success(new GetNewsPaperDefenceResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

            }
            var requestDto = new RequestGetDefencesByIds
            {
                Ids = { (await _unitOfWork.Repository<CaseNewsPaperDefense>()
                    .GetAllAsNoTracking(a => a.CaseNewsPaperId == request.Request.Dto.NewsPaperId)
                    .Select(a => a.DefenseId.ToString())
                    .ToListAsync()) },
                PageIndex = request.Request.Dto.ReferalPageNumber,
                PageSize = request.Request.Dto.ReferalPageSize
            };

            var defences = await defenseClient.GetDefencesByIds(requestDto);

            if (!defences.IsSucces)
            {
                return Result<GetNewsPaperDefenceResponse>.Error(defences.Message);
            }

            var result = new GetNewsPaperDefenceResponse
            {
                newsPaperDefenceReturnDtos = defences.Defences
                    .Select(d => new NewsPaperDefenceReturnDto
                    {
                        Id = Guid.Parse(d.Id),
                        DefenceType = d.DefenceType,
                        DefenceText = StripHtml(d.DefenceText)
                    })
                    .ToList() ,
                PageIndex = defences.PageIndex,
                PageSize = defences.PageSize,
                TotalPages = defences.TotalPages,
                TotalItems = defences.TotalItems
            };



            return Result<GetNewsPaperDefenceResponse>.Success(result, _ResourceLocalizer["GetSuccessfully"]);

        }

    }
}

