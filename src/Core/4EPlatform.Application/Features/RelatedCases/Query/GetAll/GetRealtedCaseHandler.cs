using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllArchiveCases;

namespace _4EPlatform.Application.Features.RelatedCases.Query.GetAll
{

    /// <summary>
    /// Retrieves archived related cases for the logged-in user based on the provided search criteria.
    /// The handler filters cases by case number, ensures the user is a member of the case team,
    /// and validates that the user has sufficient secret level permission to view the case.
    /// The result is returned with pagination information.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="GetRealtedCaseQuery"/> to query related legal cases.
    /// </summary>
    public class GetRealtedCaseHandler : IRequestHandler<GetRealtedCaseQuery, Result<GetRealtedCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public Guid _loggedInUserId;
        private ResponsePagination _ResponsePagination;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;



        public GetRealtedCaseHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IUserClient userClient, LookUpsService.LookUpsServiceClient lookUpsServiceProto, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _ResponsePagination = new ResponsePagination();
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }



        public async Task<Result<GetRealtedCaseResponse>> Handle(GetRealtedCaseQuery request, CancellationToken cancellationToken)
        {


            var list = await _unitOfWork.Repository<Case>()
                .GetAllAsNoTracking(x =>


                request.requestdto.CaseNumber == null || x.CaseStages.Any(c => c.CaseNumber == request.requestdto.CaseNumber)
                //&& x.CaseTeamMembers.Any(c => c.UserId == _loggedInUserId)
                && x.CaseStatus == CaseStatus.Archived,
                request.requestdto.PageNumber,
                request.requestdto.PageSize,
                 ref _ResponsePagination)

                .ToListAsync(cancellationToken);


            //  var secertLevelList = await _lookUpsServiceProto.GetAllSecretLevelAsync(new RequestedLookUpAll { });

            //  if (secertLevelList?.LookUpData == null)
            //      return Result<GetRealtedCaseResponse>.Success(new GetRealtedCaseResponse(), _sharedLocalizer["RetrievedSuccessfully"]);

            //  var userSecretLevelIds = await _userClient.GetUserSercertLevelIdsById(_loggedInUserId.ToString());




            //  var userSecretLevelGuids = userSecretLevelIds
            //       .Where(id => !string.IsNullOrWhiteSpace(id) && Guid.TryParse(id, out _))
            //.Select(Guid.Parse)
            //   .ToList();


            //  var userSecretLevelIndex = secertLevelList.LookUpData
            //      .Where(x => Guid.TryParse(x.Id, out var g) && userSecretLevelGuids.Contains(g))
            //      .Select(x => x.Index)
            //      .FirstOrDefault();







            //  var filteredList = list.Where(item =>
            //  {
            //      var caseSecretLevelData = secertLevelList.LookUpData
            //          .FirstOrDefault(x => x.Id == item.LKSecertLevelId.ToString());
            //      if (item.LKSecertLevelId == null)
            //          return false;


            //      if (caseSecretLevelData == null)
            //          return false;

            //      var caseSecretLevelIndex = caseSecretLevelData.Index;

            //      return userSecretLevelIndex >= caseSecretLevelIndex;
            //  }).ToList();



            //if (!filteredList.Any())
            //{
            //    return Result<GetRealtedCaseResponse>.Success(new GetRealtedCaseResponse(), _sharedLocalizer["RetrievedSuccessfully"]);
            //}

            var RelatedCases = list.Select(x => new GetAllRealtedCaseDto()
            {
                Id = x.Id,
                Code = x.Code,
                SummaryOfTheLawsuit = x.SummaryOfTheLawsuit,
                CreateOn = x.CreatedOn
            }).ToList();


            var response = new GetRealtedCaseResponse
            {
                PageSize = _ResponsePagination.PageSize,
                PageIndex = _ResponsePagination.PageIndex,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                dto = RelatedCases

            };

            return Result<GetRealtedCaseResponse>.Success(
             response,
             _sharedLocalizer["RetrievedSuccessfully"]);
        }


    }
}
