using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using Microsoft.AspNetCore;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.UpdateNewsPaperTemplate
{
    public class UpdateNewsPaperTemplateModelHandler : IRequestHandler<UpdateNewsPaperTemplateCommand, Result<UpdateNewsPaperTemplateResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly IWebHostEnvironment _hosting;
        private readonly Guid _loggedIn;
        private readonly IPdfHelper _pdfHelper;

        public UpdateNewsPaperTemplateModelHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, ILoginUserValidation loginUserValidation,
            IWebHostEnvironment hosting, IHttpContextAccessor httpContextAccessor, IPdfHelper pdfHelper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            this.loginUserValidation = loginUserValidation;
            _hosting = hosting;
            _loggedIn = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _pdfHelper = pdfHelper;
        }
        /// <summary>
        ///  Handles the update operation for a CaseNewsPaper entity using the provided update command.
        /// </summary>
        /// <remarks>If the specified CaseNewsPaper entity does not exist, the method returns an error
        /// result. The update operation commits changes to the database upon success.</remarks>
        /// <param name="request">The command containing the updated template information and the identifier of the CaseNewsPaper to modify.</param>
        /// <param name="cancellationToken">A token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task representing the asynchronous operation. The result contains an UpdateModelResponse indicating
        /// whether the update was successful or an error if the entity was not found.</returns>
        public async Task<Result<UpdateNewsPaperTemplateResponse>> Handle(UpdateNewsPaperTemplateCommand request, CancellationToken cancellationToken)
        {

            var caseNewsPaper = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsTracking(x => x.Id == request.CaseNewsPaperId).FirstOrDefaultAsync();

            if (caseNewsPaper == null)
                return Result.Error(_sharedLocalizer["NotFound"]);

            //حفظ القديم في النسخ السابقة
            if (!string.IsNullOrWhiteSpace(request.Request.OldNewsPaperTemplateContent))
            {
                await _unitOfWork.Repository<CaseNewsPaperComment>().AddAsync(new CaseNewsPaperComment
                {
                    CaseNewsPaperId = caseNewsPaper.Id,
                    Comment = request.Request.OldNewsPaperTemplateContent,
                    CommentPreviosType = CommentPreviosType.Manual,
                    CommentType = CommentType.PreviosVersion,
                    CreatedBy = _loggedIn,
                    CreatedOn = DateTime.Now
                });
            }

            var oldTemplateId = caseNewsPaper.TemplateId;
            caseNewsPaper.TemplateId = request.Request.TemplateId;
            caseNewsPaper.Description = request.Request.NewsPaperTemplateContent;

            string? previousPdfPath = null;
            if (PdfHelper.IsGeneratedPath(caseNewsPaper.FilePath))
            {
                previousPdfPath = caseNewsPaper.FilePath;
                caseNewsPaper.FilePath = null;
            }

            await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(caseNewsPaper);
         
            if(request.Request.TemplateId==null||(oldTemplateId != request.Request.TemplateId && oldTemplateId != null))
            {
                var oldDepartments = await _unitOfWork.Repository<CaseNewsPaperDepartment>()
                     .GetAllAsTracking(x => x.CaseNewsPaperId == caseNewsPaper.Id)
                     .Include(a=>a.CaseNewsPaperFields)
                     .ThenInclude(a => a.CaseNewsPaperFieldOptins)
                     .ToListAsync();

                foreach (var department in oldDepartments)
                {
                    department.State = State.Deleted;
                    foreach (var field in department.CaseNewsPaperFields)
                    {
                        field.State = State.Deleted;
                        foreach (var option in field.CaseNewsPaperFieldOptins)
                        {
                            option.State = State.Deleted;
                        }
                    }
                }

                await _unitOfWork.Repository<CaseNewsPaperDepartment>().UpdateRangeAsync(oldDepartments);
                await _unitOfWork.Repository<CaseNewsPaperField>().UpdateRangeAsync(oldDepartments.SelectMany(d => d.CaseNewsPaperFields).ToList());
                await _unitOfWork.Repository<CaseNewsPaperFieldOptin>()
                    .UpdateRangeAsync(oldDepartments.SelectMany(d => d.CaseNewsPaperFields).SelectMany(f => f.CaseNewsPaperFieldOptins).ToList());

            }
            

            if (request.Request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(caseNewsPaper, request.Request.CaseNewsPaperDepartments, _hosting);
           
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            if (!string.IsNullOrWhiteSpace(previousPdfPath))
                _pdfHelper.DeleteGeneratedFile(previousPdfPath, _hosting);

            return Result<UpdateNewsPaperTemplateResponse>
                .Success(new UpdateNewsPaperTemplateResponse()
                { CaseNewsPaperId = caseNewsPaper.Id },
                _sharedLocalizer["Success"]);
        }
    }
}
