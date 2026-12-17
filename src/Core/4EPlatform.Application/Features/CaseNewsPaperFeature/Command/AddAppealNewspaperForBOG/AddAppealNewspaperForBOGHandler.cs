using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG.Validator;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddAppealNewspaperForBOG
{
    public class AddAppealNewspaperForBOGHandler : IRequestHandler<AddAppealNewspaperForBOGCommand, Result<AddAppealNewspaperForBOGResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IWebHostEnvironment _hosting;

        public AddAppealNewspaperForBOGHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _hosting = hosting;
        }

        /// <summary>
        /// Creates an appeal newspaper entry for the Board of Governors (BOG) for a specific case, validating team membership and case existence before adding the newspaper record.
        /// </summary>
        public async Task<Result<AddAppealNewspaperForBOGResponse>> Handle(AddAppealNewspaperForBOGCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ValidateCase = await new AddAppealNewspaperForBOGRequestValidator(_stringLocalizer).ValidateAsync(request.Request, cancellationToken);

                if (!ValidateCase.IsValid)
                    return Result.Error(new ErrorList(ValidateCase.Errors.Select(e => e.ErrorMessage).ToList()));

                var CaseEntity = await _unitOfWork.Repository<Case>()
                                                  .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.CaseStatus == CaseStatus.StudyingAppealRequest)
                                                  .FirstOrDefaultAsync(cancellationToken);
                if (CaseEntity is null)
                    return Result.NotFound(_stringLocalizer["CaseNotFound"]);




                //if (DateTime.Now >= CaseEntity.FromRegulatoryDuration)
                //    return Result.Unavailable(_stringLocalizer["InvalidRegulatoryDuration"]);

                var CaseStage = CaseEntity.CaseStages.FirstOrDefault(x => x.Id == request.Request.CaseStageId && (x.LKPleadingStage?.pleadingData == PleadingData.Elementary || x.LKPleadingStage?.pleadingType == pleadingType.Implement));

                if (CaseStage is null)
                    return Result.NotFound(_stringLocalizer["CaseStageNotFound"]);

                //var previousCaseStage = CaseStage.ParentCaseStage;

                //if (previousCaseStage == null)
                //    return Result.NotFound(_stringLocalizer["NotFoundPreviosCaseStage"]);

                var PleadindstageEntity = await _unitOfWork.Repository<PleadingStage>()
                                                      .GetAllAsTracking(x => x.pleadingType == pleadingType.PreparingAnAppealBrief && x.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                                                      .FirstOrDefaultAsync();

                if (PleadindstageEntity == null)
                    return Result.NotFound(_stringLocalizer["PleadingStageNotFound"]);

                //var code = CodeGeneratorHelper.GenerateCode();

                var LegalStudyTeamMember = CaseEntity.CaseTeamMembers
                    .Where(x => x.TeamMemberType == TeamMemberType.LegalStudy
                                && x.IsActive == true
                                && x.teamMemberChangeType == TeamMemberChangeType.Main
                                && (CaseStage.IsExecution
                                    ? x.StageTeamMemberType != StageTeamMemberType.Pleading
                                    : x.StageTeamMemberType != StageTeamMemberType.Execution))
                    .FirstOrDefault();

                if (LegalStudyTeamMember is null)
                    return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

                LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);

                var CaseStageEntity = new Domain.Models.CaseModels.CaseStage()
                {
                    IsClaimed = true,
                    LKPleadingStageId = PleadindstageEntity.Id,
                    LkCaseStatusId = PleadindstageEntity.LKCaseStatusId,
                    IsExecution = CaseStage.IsExecution,
                    ParentCaseStageId = CaseStage.Id,
                    CaseStageStatus = CaseStageStatus.Inprogress,
                    CourtAreaId = request.Request.CourtAreaId,
                    CaseNumber = request.Request.Code,
                    CaseId = request.Request.CaseId,

                };
                CaseEntity.CaseStages.Add(CaseStageEntity);



                var NewspaperForBOG = new CaseNewsPaper
                {
                    CaseId = request.Request.CaseId,
                    CaseStage = CaseStageEntity,
                    TemplateId = request.Request.TemplateId,
                    Description = request.Request.NewsPaperTemplateContent,
                    SourceType = SourceType.BOG,
                    CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                    CaseStatus = CaseStatus.UnderStudy,
                    CaseTeamMemberId = LegalStudyTeamMember.Id,
                };
                CaseEntity.CaseNewsPapers.Add(NewspaperForBOG);
                if (request.Request.TemplateId != null)
                    await AddCaseNewsPaperDepartmentHelper.Add(NewspaperForBOG, request.Request.CaseNewsPaperDepartments, _hosting);



                CaseStage.CaseStageStatus = CaseStageStatus.Finished;
                CaseStage.FinishedDate = DateTime.Now;

                await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CaseStage);

                CaseEntity.CaseStatus = CaseStatus.UnderStudy;
                CaseEntity.RegulatoryDurationId = null;
                CaseEntity.ToRegulatoryDuration = null;
                CaseEntity.FromRegulatoryDuration = null;

                if (request.Request.Code != null)
                    CaseEntity.Code = request.Request.Code;

                await _unitOfWork.Repository<Case>().UpdateAsync(CaseEntity);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();



                return Result.Success(new AddAppealNewspaperForBOGResponse() { NewspaperId = NewspaperForBOG.Id }, _stringLocalizer["AddedSuccessfully"]);
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
    }
}
