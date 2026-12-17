using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG.Validator;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForBOG
{
    public class AddHighNewspaperForBOGHandler : IRequestHandler<AddHighNewspaperForBOGCommand, Result<AddHighNewspaperForBOGResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IWebHostEnvironment _hosting;


        public AddHighNewspaperForBOGHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _hosting = hosting;
        }
        /// <summary>
        /// Creates a high-level (objection) newspaper entry for the Board of Governors (BOG) for a case, after validating team membership.
        /// </summary>
        public async Task<Result<AddHighNewspaperForBOGResponse>> Handle(AddHighNewspaperForBOGCommand request, CancellationToken cancellationToken)
        {
            var ValidateCase = await new AddHighNewspaperForBOGRequestValidator(_stringLocalizer).ValidateAsync(request.Request, cancellationToken);

            if (!ValidateCase.IsValid)
                return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));

            var CaseEntity = await _unitOfWork.Repository<Case>()
                                              .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.CaseStatus == CaseStatus.StudyingObjectionRequest)
                                              .FirstOrDefaultAsync(cancellationToken);
            if (CaseEntity is null)
                return Result.NotFound(_stringLocalizer["StudyingObjectionRequestNotFound"]);




            //if (DateTime.Now >= CaseEntity.FromRegulatoryDuration)
            //    return Result.Unavailable(_stringLocalizer["InvalidRegulatoryDuration"]);

            var CaseStage = CaseEntity.CaseStages
                                      .OrderByDescending(x => x.CreatedOn)
                                      .FirstOrDefault(x => x.Id == request.Request.CaseStageId && x.LKPleadingStage.pleadingData == PleadingData.Appeal);

            if (CaseStage is null)
                return Result.NotFound(_stringLocalizer["CaseStageNotFound"]);

            //var previousCaseStage = CaseStage.ParentCaseStage;

            //if (previousCaseStage == null)
            //    return Result.NotFound(_stringLocalizer["NotFoundPreviosCaseStage"]);

            var PleadindstageEntity = await _unitOfWork.Repository<PleadingStage>()
                                                   .GetAllAsTracking(x => x.pleadingType == pleadingType.PreparingAHighLevelNewspaper && x.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                                                   .FirstOrDefaultAsync();
            if (PleadindstageEntity == null)
                return Result.NotFound(_stringLocalizer["PleadingStageNotFound"]);
            //var code = CodeGeneratorHelper.GenerateCode();
            var CaseStageEntity = new Domain.Models.CaseModels.CaseStage()
            {
                IsClaimed = true,
                LKPleadingStageId = PleadindstageEntity.Id,
                LkCaseStatusId = PleadindstageEntity.LKCaseStatusId,
                IsExecution = CaseStage?.IsExecution ?? request.Request.IsExecution,
                ParentCaseStageId = null,
                CaseStageStatus = CaseStageStatus.Inprogress,
                CourtAreaId = request.Request.CourtAreaId,
                CaseId = CaseEntity.Id,
                CaseNumber = request.Request.Code,
                Index = CaseStage?.Index + 1
            };
            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(CaseStageEntity);
            await _unitOfWork.SaveChangesAsync();

            PleadindstageEntity.CaseStages.Add(CaseStageEntity);

            await _unitOfWork.Repository<PleadingStage>().UpdateAsync(PleadindstageEntity);

            var LegalStudyTeamMember = CaseEntity.CaseTeamMembers.Where(x => x.TeamMemberType == TeamMemberType.LegalStudy && x.IsActive == true && x.teamMemberChangeType == TeamMemberChangeType.Main)
                                                     .FirstOrDefault();

            if (LegalStudyTeamMember is null)
                return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

            var NewspaperForBOG = new CaseNewsPaper
            {
                CaseId = request.Request.CaseId,
                CaseStageId = CaseStageEntity.Id,
                TemplateId = request.Request.TemplateId,
                Description = request.Request.NewsPaperTemplateContent,
                SourceType = SourceType.BOG,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                FieldContained = request.Request.FieldContained,
                CaseTeamMemberId = LegalStudyTeamMember.Id,
                CaseStatus = CaseStatus.UnderStudy,
            };
            if (request.Request.TemplateId != null)
                await AddCaseNewsPaperDepartmentHelper.Add(NewspaperForBOG, request.Request.CaseNewsPaperDepartments, _hosting);

            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperForBOG);

            LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);

            if (CaseStage != null)
            {
                CaseStage.CaseStageStatus = CaseStageStatus.Finished;
                CaseStage.FinishedDate = DateTime.Now;
                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CaseStage);
            }


            CaseEntity.CaseStatus = CaseStatus.UnderStudy;
            CaseEntity.PleadingStatus = PleadingStatus.SubmitRequest;
            CaseEntity.RegulatoryDurationId = null;
            CaseEntity.ToRegulatoryDuration = null;
            CaseEntity.FromRegulatoryDuration = null;

            if (request.Request.Code != null)
                CaseEntity.Code = request.Request.Code;

            await _unitOfWork.Repository<Case>().UpdateAsync(CaseEntity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();



            return Result.Success(new AddHighNewspaperForBOGResponse() { NewspaperId = NewspaperForBOG.Id }, _stringLocalizer["AddedSuccessfully"]);
        }
    }
}
