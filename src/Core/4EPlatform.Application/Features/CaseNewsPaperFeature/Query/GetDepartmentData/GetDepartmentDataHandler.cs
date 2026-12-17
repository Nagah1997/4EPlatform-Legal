using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.TemplateClient;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Query.GetDepartmentData
{
    public class GetDepartmentDataHandler : IRequestHandler<GetDepartmentDataQuery, Result<GetDepartmentDataResponse>>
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

        private readonly ITemplateClient _templateClient;
        public GetDepartmentDataHandler(
            IUnitOfWork unitOfWork,
            IWebHostEnvironment hosting,
            IStringLocalizer<SharedResource> ResourceLocalizer,
            IMapper mapper,
            IHttpContextAccessor httpContextAccessor,
            IUserClient userClient,
            ILookupClient lookUpsServiceProto,
            IValidateUserLevelSecret validateUserLevelSecret,
            ILoginUserValidation loginUserValidation,
            ITemplateClient templateClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;

            _loggedInUser =
                LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
            _responsePagination = new ResponsePagination();
            _templateClient = templateClient;
        }
        /// <summary>
        /// Retrieves department data based on the specified query and returns the result asynchronously.
        /// </summary>
        /// <param name="request">The query containing parameters for retrieving department data.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task representing the asynchronous operation, containing the result of the department data retrieval.</returns>
        public async Task<Result<GetDepartmentDataResponse>> Handle(GetDepartmentDataQuery request, CancellationToken cancellationToken)
        {
            var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsNoTracking(x => x.Id == request.Request.getDepartmentDataDTO.NewsPaperID)
                 .Where(a=>a.CaseNewsPaperDepartments.Any(d => d.State == State.NotDeleted))                                           
                .Select(x => new
                                                                         {
                                                                             Departments = x.CaseNewsPaperDepartments.Select(department => new
                                                                             {
                                                                                 department.Id,
                                                                                 department.DepartmentIdentity,
                                                                                 department.Name,

                                                                                 Fields = department.CaseNewsPaperFields.Select(field => new
                                                                                 {
                                                                                     field.Id,
                                                                                     field.FiledIdentity,
                                                                                     field.FieldName,
                                                                                     field.FieldValue,

                                                                                     Options = field.CaseNewsPaperFieldOptins.Select(option => new
                                                                                     {
                                                                                         option.Id,
                                                                                         option.OptionName,
                                                                                         option.OptionValue
                                                                                     }).ToList()
                                                                                 }).ToList()
                                                                             }).ToList()
                                                                         }).FirstOrDefaultAsync(cancellationToken);

            if (newspaper == null)
                return Result<GetDepartmentDataResponse>.NotFound(_ResourceLocalizer["NotFound"]);


            var departmentIds = newspaper.Departments.Select(x => x.DepartmentIdentity.ToString()).ToList();

            var fieldIds = newspaper.Departments.SelectMany(x => x.Fields).Select(x => x.FiledIdentity.ToString()).ToList();

            var optionIds = newspaper.Departments.SelectMany(x => x.Fields).SelectMany(x => x.Options).Select(x => x.Id.ToString()).ToList();


            var templateResponse = await _templateClient.GetDepartmentDataByIds(departmentIds, fieldIds, optionIds);

            if (templateResponse == null)
                return Result<GetDepartmentDataResponse>.Error(_ResourceLocalizer["SomethingWentWrong"]);


            var templateDepartments = templateResponse.Departments.ToDictionary(x => Guid.Parse(x.Id));

            var templateFields = templateResponse.Fields.ToDictionary(x => Guid.Parse(x.Id));

            var templateOptions = templateResponse.Options.GroupBy(x => Guid.Parse(x.TemplateDepartmentFieldId)).ToDictionary(x => x.Key, x => x.ToList());


            var response = new GetDepartmentDataResponse
            {
                Departments = newspaper.Departments.Select(department =>
                    {
                        templateDepartments.TryGetValue(department.DepartmentIdentity, out var templateDepartment);

                        return new DepartmentDataResponse
                        {
                            Id = department.Id,
                            IdentityId = department.DepartmentIdentity,
                            Name = department.Name,
                            Description = templateDepartment?.Description,
                            IsExpandable = templateDepartment?.IsExpandable ?? false,
                            IsDefaultFoldable = templateDepartment?.IsDefaultFoldable ?? false,
                            TemplateId = string.IsNullOrEmpty(templateDepartment?.TemplateId) ? null : Guid.Parse(templateDepartment.TemplateId),
                            FieldsLocation = templateDepartment?.FieldsLocation,
                            Fields = department.Fields.Select(field =>
                            {
                                templateFields.TryGetValue(field.FiledIdentity, out var templateField);

                                return new FieldDataResponse
                                {
                                    Id = field.Id,
                                    IdentityId = field.FiledIdentity,

                                    TemplateDepartmentId = templateField?.TemplateDepartmentId == null || string.IsNullOrEmpty(templateField.TemplateDepartmentId) ? null : Guid.Parse(templateField.TemplateDepartmentId),
                                    FieldsType = templateField?.FieldsType ?? 0,
                                    Name = templateField?.Name,
                                    Placeholder = templateField?.Placeholder,
                                    IsRequired = templateField?.IsRequired ?? false,

                                    TextType = templateField?.TextType == 0 ? null : templateField?.TextType,

                                    MinLength = templateField?.MinLength,
                                    MaxLength = templateField?.MaxLength,
                                    MessageError = templateField?.MessageError,

                                    DateTimeType = templateField?.DateTimeType == 0 ? null : templateField?.DateTimeType,

                                    DocumentType = templateField?.DocumentType == 0 ? null
                                        : templateField?.DocumentType,

                                    FileSize = templateField?.FileSize,
                                    MaxHeight = templateField?.MaxHeight,
                                    MaxWidth = templateField?.MaxWidth,

                                    ImageType = templateField?.ImageType == 0 ? null : templateField?.ImageType,
                                    FieldName = field.FieldName,
                                    FieldValue = field.FieldValue,

                                    Options = field.Options.Select(option => new OptionDataResponse
                                    {
                                        Id = option.Id,
                                        OptionName = option.OptionName,
                                        OptionValue = option.OptionValue
                                    }).ToList()
                                };
                            }).ToList()
                        };
                    }).ToList()
            };


            return Result<GetDepartmentDataResponse>.Success(response, _ResourceLocalizer["GetSuccessfully"]);
        }
    }
}