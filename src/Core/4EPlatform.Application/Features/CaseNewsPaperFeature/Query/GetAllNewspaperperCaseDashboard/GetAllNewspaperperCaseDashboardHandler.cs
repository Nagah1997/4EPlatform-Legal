using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.GetAllNewspaperperCaseDashboard;
using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetAllNewspaperperCaseDashboard
{
    public class GetAllNewspaperperCaseDashboardHandler : IRequestHandler<GetAllNewspaperperCaseDashboardQuery, Result<GetAllNewspaperperCaseDashboardResponse>>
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



        public GetAllNewspaperperCaseDashboardHandler(IUnitOfWork unitOfWork,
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
            _responsePagination = new ResponsePagination();
        }


        /// <summary>
        /// Retrieves a paginated list of all newspapers for a specific case for dashboard display, including status, type, and team member details.
        /// </summary>
        public async Task<Result<GetAllNewspaperperCaseDashboardResponse>> Handle(GetAllNewspaperperCaseDashboardQuery request, CancellationToken cancellationToken)
        {
            var validation = new GetAllNewspaperperCaseDashboardResponseDTOValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request.Dto);
            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

            var CasesIds = new List<Guid>();

            if (request.Dto.CaseID == null || request.Dto.CaseID == Guid.Empty)
            {
                CasesIds = await _unitOfWork.Repository<Case>()
                                            .GetAllAsNoTracking(a => a.CaseTeamMembers.Any(m=> m.UserId == _loggedInUser) && a.IsFinished != true)
                                            .Select(a => a.Id)
                                            .ToListAsync();
            }
            else
            {
                //var IsLoginUserInCase = await _unitOfWork.Repository<CaseTeamMember>()
                //                                        .GetAllAsNoTracking(a => a.UserId == _loggedInUser && a.CaseId == request.Dto.CaseID.Value && a.CaseMemberProgress != CaseMemberProgress.Finished)
                //                                        .AnyAsync();
                //if (!IsLoginUserInCase)
                //    return Result<GetAllNewspaperperCaseDashboardResponse>.Success(new GetAllNewspaperperCaseDashboardResponse(), _ResourceLocalizer["RetrievedSuccessfully"]);

                CasesIds.Add(request.Dto.CaseID.Value);
            }

            var newspapers = await _unitOfWork.Repository<CaseNewsPaper>()
                                            .GetAllAsNoTracking(a => (a.CaseId == null || CasesIds.Contains(a.CaseId.Value)) 
                                              && a.SourceType == request.Dto.sourceType, request.Dto.PageNumber, request.Dto.PageSize, 
                                              ref _responsePagination)
                                            .Select(a => new GetAllNewspaperperCaseDashboardResponseDTO
                                            {
                                                Id = a.Id,
                                                caseID = a.CaseId.Value,
                                                Name = a.Name,
                                                CaseNewsPaperType = a.CaseNewsPaperType,
                                                CaseStatus = a.CaseStatus,
                                                SourceType = a.SourceType,
                                                FileUrl = a.FilePath,
                                                CreatedFrom = (DateTime.Now - a.CreatedOn).Days,
                                                pleadingData = a.CaseStage != null &&
                                                               a.CaseStage.LKPleadingStage != null &&
                                                               a.CaseStage.LKPleadingStage.pleadingData.HasValue ? a.CaseStage.LKPleadingStage.pleadingData.Value : 0,
                                                CaseName = a.Case != null ? a.Case.CaseName : "",
                                                RegulatoryDuration =
                                                a.Case != null &&
                                                a.Case.ToRegulatoryDuration.HasValue &&
                                                a.Case.FromRegulatoryDuration.HasValue
                                                    ? (a.Case.ToRegulatoryDuration.Value - a.Case.FromRegulatoryDuration.Value).Days : 0,
                                                regulatoryDurationType = a.Case.RegulatoryDuration.regulatoryDurationType,
                                                RegulatoryDurationNameArNameAr = a.Case.RegulatoryDuration.NameAr,
                                                RegulatoryDurationNameEn = a.Case.RegulatoryDuration.NameEn,
                                                IsReplayed = a.ReplyNewsPaperReplies.Any() ? true : false,
                                                createdByData = new TeamMemerInfo
                                                {
                                                    Id = a.CreatedBy
                                                },
                                                teamMemerInfos = a.Case.CaseTeamMembers.Select(a => new TeamMemerInfo
                                                {
                                                    Id = a.UserId != null ? a.UserId.Value : default,
                                                    TeamMemberType = a.TeamMemberType
                                                }).ToList(),
                                                DepositDate = a.DepositDate,
                                                ApprovalDate = a.ApprovalDate,
                                                createdat = a.CreatedOn
                                            })
                                            .ToListAsync();

            var TeamMembersIDs = newspapers.SelectMany(a => a.teamMemerInfos.Select(b => b.Id.ToString())
                                           .Concat(new[] { a.createdByData.Id.ToString() }))
                                           .ToList();

            var TeamMemberData = await _userClient.GetUsersByIds(TeamMembersIDs);

            var usersDict = TeamMemberData.ToDictionary(x => x.UserId.ToString().ToLower(), x => x);

            foreach (var newspaper in newspapers)
            {
                foreach (var teamMember in newspaper.teamMemerInfos)
                {
                    if (usersDict.TryGetValue(teamMember.Id.ToString().ToLower(), out var userData))
                    {
                        teamMember.Name = userData.FirstName + " " + userData.SecondName + " " + userData.ThirdName;
                        teamMember.ImgUrl = userData.ImgUrl;
                    }
                }
                ;

                if (usersDict.TryGetValue(newspaper.createdByData.Id.ToString().ToLower(), out var creatorData))
                {
                    newspaper.createdByData.Name = creatorData.FirstName + " " + creatorData.SecondName + " " + creatorData.ThirdName;
                    newspaper.createdByData.ImgUrl = creatorData.ImgUrl;
                }
            }
            return Result<GetAllNewspaperperCaseDashboardResponse>.Success(new GetAllNewspaperperCaseDashboardResponse
            {
                Newspapers = newspapers,
                ResponsePagination = _responsePagination
            }, _ResourceLocalizer["GetSuccessfully"]);


        }
    }
}
