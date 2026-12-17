

namespace _4EPlatform.Application.Features.Litigants.Query.GetSettBureau
{
    public class GetSettBureauHandler : IRequestHandler<GetSettBureauQuery, Result<GetSettBureauResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        private readonly LookUpsService.LookUpsServiceClient _lookUpsServiceProto;


        public GetSettBureauHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            LookUpsService.LookUpsServiceClient lookUpsServiceProto)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _lookUpsServiceProto = lookUpsServiceProto;
        }

        /// <summary>
        /// Retrieves settlement bureau data relevant to a specific case.
        /// </summary>
        public async Task<Result<GetSettBureauResponse>> Handle(GetSettBureauQuery request, CancellationToken cancellationToken)
        {
            var identityTypesResponse = await _lookUpsServiceProto.GetAllIdentityTypeAsync(new RequestedLookUpAll());
            var identityTypesDict = identityTypesResponse.LookUpData
                .Where(x => Guid.TryParse(x.Id, out _))
                .ToDictionary(x => Guid.Parse(x.Id).ToString(), x => x.NameAr);

            var SettBureau = _unitOfWork.Repository<Litigant>()
                .GetAllAsNoTracking(x => x.IsBureau == true).Select(x => new SettBureauDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    PhoneNumber = x.PhoneNumber,
                    IdentityNumber = x.IdentityNumber,
                    LKIdentityTypeId = x.LKIdentityTypeId,
                    IsBureau = x.IsBureau,

                }).FirstOrDefault();

            if (SettBureau == null)
                return Result<GetSettBureauResponse>.Error(_sharedLocalizer["NotFound"]);
            SettBureau.IdentityTypeName = SettBureau.LKIdentityTypeId.HasValue
                    ? identityTypesDict.GetValueOrDefault(SettBureau.LKIdentityTypeId.Value.ToString())
                    : null;


            return Result<GetSettBureauResponse>.Success(new GetSettBureauResponse { settBureauDto = SettBureau }, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

