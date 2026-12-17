using _4EPlatform.Application.Helpers.LoginUserValidation;

namespace _4EPlatform.Application.Features.CaseFeature.Query.GetCasePerson
{
    public class GetCasePersonHandler : IRequestHandler<GetCasePersonQuery, Result<GetCasePersonResponse>>
    {

        private readonly IUnitOfWork _unit;
        private IStringLocalizer<SharedResource> _localizer;
        private readonly Guid _loggedInUser;
        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;
        private readonly IUserClient _userClient;
        private readonly ILoginUserValidation _loginUserValidation;

        public GetCasePersonHandler(IUnitOfWork unit, IStringLocalizer<SharedResource> localizer, IHttpContextAccessor httpContext, LookUpsService.LookUpsServiceClient lookUpsServiceProto, IUserClient userClient, ILoginUserValidation loginUserValidation)
        {
            _unit = unit;
            _localizer = localizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            _lookUpsServiceProto = lookUpsServiceProto;
            _userClient = userClient;
            _loginUserValidation = loginUserValidation;
        }
        /// <summary>
        ///  Handle method to retrieve case persons based on the provided case ID.
        ///  It checks if the case exists and if the logged-in user has the necessary permissions to access the case information. 
        ///  If the case is found and the user is authorized, it returns a list of case persons associated with the case.
        /// </summary>
        /// <returns>Task<Result<GetCasePersonResponse>></returns>
        /// <exception cref="InvalidOperationException"></exception>
        /// <exception cref="RpcException"></exception>
        ///

        public async Task<Result<GetCasePersonResponse>> Handle(GetCasePersonQuery request, CancellationToken cancellationToken)
        {
            var CaseEntity = await _unit.Repository<Case>()
                                        .GetAllAsNoTracking(x => x.Id == request.request.CaseId)
                                        .FirstOrDefaultAsync();
            if (CaseEntity is null)
                return Result<GetCasePersonResponse>.NotFound(_localizer["NotFound"]);



            if (!CaseEntity.CaseTeamMembers.Any(_loginUserValidation.IsLoginUserInTeamMebmer(CaseEntity.Id).Compile()))
            {
                await _loginUserValidation.CheckLoginUserSecretLevel(null, CaseEntity.LKSecertLevelId, CaseEntity.Id);
            }


            var IdentityTypes = await _lookUpsServiceProto.GetAllIdentityTypeAsync(new RequestedLookUpAll(), cancellationToken: cancellationToken);
            var CasePersons = CaseEntity.CasePersons.Select(x => new GetCasePersonDto
            {
                Id = x.LitigantId,
                Name = x.Litigant.Name,
                PhoneNumber = x.Litigant.PhoneNumber,
                IdentityNumber = x.Litigant.IdentityNumber,
                IdentityType = IdentityTypes.LookUpData.FirstOrDefault(t => t.Id == x.Litigant.LKIdentityTypeId.ToString())?.NameAr ?? string.Empty,
                CasePersonType = x.CasePersonType
            }).ToList();

            return Result<GetCasePersonResponse>.Success(new GetCasePersonResponse
            {
                CasePersons = CasePersons,
                IsClaimed = CaseEntity.IsClaimed ?? true
            }, _localizer["RetriviedSuccessfully"]);

        }
    }
}