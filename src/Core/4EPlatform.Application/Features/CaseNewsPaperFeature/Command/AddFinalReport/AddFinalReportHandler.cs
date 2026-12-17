using _4EPlatform.Domain.Models.CaseNewsPaperModels;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport
{
    public class AddFinalReportHandler : IRequestHandler<AddFinalReportCommand, Result<AddFinalReportResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _resourceLocalizer;
        private readonly IValidator<AddFinalReportRequest> _validator;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;


        public AddFinalReportHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> resourceLocalizer,
            IValidator<AddFinalReportRequest> validator,
            IHttpContextAccessor _httpContextAccessor
,
            IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _resourceLocalizer = resourceLocalizer;
            _validator = validator;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _hosting = hosting;
        }

        /// <summary>
        /// Creates a final report newspaper for a case, validating the logged-in user's authorization and the required stage conditions.
        /// </summary>
        public async Task<Result<AddFinalReportResponse>> Handle(AddFinalReportCommand query, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(query.Request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return Result<AddFinalReportResponse>.Error(
                    new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }



            var finalReportNewsPaper = new CaseNewsPaper
            {
                Name = query.Request.Name,
                CaseId = query.Request.CaseId,
                TemplateId = query.Request.TemplateId,
                Description = query.Request.NewsPaperTemplateContent,
                SourceType = SourceType.BOG,
                CaseNewsPaperType = CaseNewsPaperType.FinalReport,
                CaseStatus = CaseStatus.AwaitingFinalReport,
            };
            if (query.Request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(finalReportNewsPaper, query.Request.CaseNewsPaperDepartments, _hosting);


            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(finalReportNewsPaper);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Result<AddFinalReportResponse>.Success(
                new AddFinalReportResponse
                {
                    NewspaperId = finalReportNewsPaper.Id
                },
                _resourceLocalizer["AddedSuccessfully"]);
        }
    }
}
