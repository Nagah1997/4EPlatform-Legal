using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddCaseStageFromSecrter
{
    public class AddCaseStageFromSecrterHandler : IRequestHandler<AddCaseStageFromSecrterCommand, Result<AddCaseStageFromSecrterResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly Guid _loggedInUser;
        private readonly IWebHostEnvironment _hosting;

        public AddCaseStageFromSecrterHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> shareLocalizer, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _shareLocalizer = shareLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _hosting = hosting;
        }
        /// <summary>
        /// Handles adding a new case stage by a legal secretary.
        /// First validates that the logged-in user is an active legal secretary in a case team.
        /// Then creates a new pleading stage and links it to a new case stage.
        /// If the case is claimed, the judgment number is stored.
        /// Otherwise, an attachment is uploaded and saved as a case newspaper record.
        /// Finally, all entities are saved and the operation returns a success result.
        /// </summary>
        public async Task<Result<AddCaseStageFromSecrterResponse>> Handle(AddCaseStageFromSecrterCommand request, CancellationToken cancellationToken)
        {

            var validation = new AddCaseStageValidation(_shareLocalizer);
            var validationResult = validation.Validate(request.addCaseStageFromSecrterRequest);

            var LoggedInUserTeamMember = await _unitOfWork.Repository<CaseTeamMember>()
                                                      .GetAllAsTracking(a => a.UserId == _loggedInUser && a.CaseId == request.addCaseStageFromSecrterRequest.CaseID && a.IsActive == true && a.teamMemberChangeType == TeamMemberChangeType.Main)
                                                      .FirstOrDefaultAsync();

            if (LoggedInUserTeamMember == null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["UserNotAuthorized"] }));

            var pleadingStage = await _unitOfWork.Repository<PleadingStage>()
                                           .GetAllAsNoTracking(a => a.Id == request.addCaseStageFromSecrterRequest.PleadingID).FirstOrDefaultAsync();
            if (pleadingStage == null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["PleadingStageNotFound"] }));

            if(request.addCaseStageFromSecrterRequest.Isclaimed == false && pleadingStage.pleadingData==PleadingData.Request)
            {
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["YouCantStartWithRequestCaseStageFormRival"] }));
            }

            int maxIndex = (await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                .GetAllAsNoTracking(a => a.CaseId == request.addCaseStageFromSecrterRequest.CaseID)
                                .MaxAsync(a => (int?)a.Index)) ?? 0;



            if (LoggedInUserTeamMember.TeamMemberType == TeamMemberType.LegalSupervisor && LoggedInUserTeamMember.Case.CaseStatus == CaseStatus.PendingTeamFormationExecution)
            {
                var CurentCaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                        .GetAllAsTracking(a => a.Id == request.addCaseStageFromSecrterRequest.CaseStageId).FirstOrDefaultAsync();
                if (CurentCaseStage == null)
                    return Result.Error(new ErrorList(new List<string> { _shareLocalizer["CaseStageNotFound"] }));


                var CaseStageID = await UpdateOnly(CurentCaseStage, request, pleadingStage);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<AddCaseStageFromSecrterResponse>.Success(new AddCaseStageFromSecrterResponse { CaseStageId = CaseStageID }, _shareLocalizer["CreatedSuccessfully"]);
            }
            else if (LoggedInUserTeamMember.TeamMemberType == TeamMemberType.LegalSecretary && (LoggedInUserTeamMember.Case.CaseStatus == CaseStatus.Archived || LoggedInUserTeamMember.Case.CaseStatus == CaseStatus.NewForExecution))
            {
                if (pleadingStage.IsExecution != true)
                {
                    return Result.Error(new ErrorList(new List<string> { _shareLocalizer["PleadingStageShouldBeExecution"] }));
                }

                if (request.addCaseStageFromSecrterRequest.CaseStageId != null)
                {
                    var CurentCaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                            .GetAllAsTracking(a => a.Id == request.addCaseStageFromSecrterRequest.CaseStageId).FirstOrDefaultAsync();
                    if (CurentCaseStage == null)
                        return Result.Error(new ErrorList(new List<string> { _shareLocalizer["CaseStageNotFound"] }));

                    if (pleadingStage.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Requset)
                    {
                        CurentCaseStage.Case.ExecutionStatus = ExecutionStatus.SubmitRequest;
                    }
                    else
                    {
                        CurentCaseStage.Case.ExecutionStatus = ExecutionStatus.InProgress;
                    }

                    LoggedInUserTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;

                    var CaseStageID = await UpdateOnly(CurentCaseStage, request, pleadingStage);



                    await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CurentCaseStage);

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();

                    return Result<AddCaseStageFromSecrterResponse>.Success(new AddCaseStageFromSecrterResponse { CaseStageId = CaseStageID }, _shareLocalizer["CreatedSuccessfully"]);

                }
                else
                {
                    var caseStageResult = await CreateOnly(request, pleadingStage, maxIndex);

                    LoggedInUserTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;

                    if (!caseStageResult.IsSuccess)
                        return Result.Error(new ErrorList(caseStageResult.Errors));

                    LoggedInUserTeamMember.Case.CaseStatus = CaseStatus.NewForExecution;
                    await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LoggedInUserTeamMember);
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();

                    return Result<AddCaseStageFromSecrterResponse>.Success(
                        new AddCaseStageFromSecrterResponse
                        {
                            CaseStageId = caseStageResult.Value
                        },
                        _shareLocalizer["CreatedSuccessfully"]
                    );
                }

            }
            else
            {
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["ThereIsNoSecrterOrSupervisorInProgress"] }));

            }

        }

        private async Task<Guid> UpdateOnly(Domain.Models.CaseModels.CaseStage CurentCaseStage, AddCaseStageFromSecrterCommand request, PleadingStage pleadingStage)
        {

            CurentCaseStage.ExectionDocument = request.addCaseStageFromSecrterRequest.ExectionDocument;
            CurentCaseStage.LKPleadingStageId = request.addCaseStageFromSecrterRequest.PleadingID;
            CurentCaseStage.LkCaseStatusId = request.addCaseStageFromSecrterRequest.LkCaseStatusID;
            CurentCaseStage.IsExecution = pleadingStage.IsExecution;

            if (request.addCaseStageFromSecrterRequest.ExectionDocument == ExectionDocument.File)
            {
                string? filePath = null;
                if (request.addCaseStageFromSecrterRequest.File != null)
                {
                    filePath = await Upload.UploadFileSmartAsync(request.addCaseStageFromSecrterRequest.File, _hosting, $"CaseStageDocs");
                    CurentCaseStage.FilePath = filePath;
                    CurentCaseStage.FileName = Upload.GetFileName(request.addCaseStageFromSecrterRequest.File.FileName) ;
                    CurentCaseStage.JudgmentNumber = null;
                }
            }
            else
            {
                CurentCaseStage.JudgmentNumber = request.addCaseStageFromSecrterRequest.GudgeNumber;
                CurentCaseStage.FilePath = null;
                CurentCaseStage.FileName = null;

            }
            if (request.addCaseStageFromSecrterRequest.Isclaimed == false)
            {
                if (request.addCaseStageFromSecrterRequest.EnemyNewspaper != null)
                {
                    CurentCaseStage.IsClaimed = false;
                    var caseNewsPaper = new CaseNewsPaper
                    {
                        CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                        SourceType = SourceType.Rival,
                        IsFinished = true,
                        FilePath = await Upload.UploadFileSmartAsync(request.addCaseStageFromSecrterRequest.EnemyNewspaper.EnemyNewspaperFile, _hosting, $"CaseStageDocs"),
                        CaseStageId = CurentCaseStage.Id
                    };

                    var caseEntity = await _unitOfWork.Repository<Case>().GetAllAsTracking(c => c.Id == request.addCaseStageFromSecrterRequest.CaseID).FirstOrDefaultAsync();

                    var executionRegulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                                                                       .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim)
                                                                       .Select(r => new { r.Id, r.NumberOfDays }).FirstOrDefaultAsync();

                    if (executionRegulatoryDuration != null)
                    {
                        var now = DateTime.Now;
                        caseEntity.RegulatoryDurationId = executionRegulatoryDuration.Id;
                        caseEntity.FromRegulatoryDuration = now;
                        caseEntity.ToRegulatoryDuration = now.AddDays((double)executionRegulatoryDuration.NumberOfDays);
                    }

                    await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CurentCaseStage);
                    await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(caseNewsPaper);


                }
            }
            else
            {
                CurentCaseStage.IsClaimed = true;
                var newspaper = await _unitOfWork.Repository<CaseNewsPaper>()
                                    .GetAllAsTracking(a => a.CaseStageId == CurentCaseStage.Id && a.SourceType == SourceType.Rival && a.CaseNewsPaperType == CaseNewsPaperType.NewPaper)
                                    .FirstOrDefaultAsync();
                if (newspaper != null)
                {
                    newspaper.State = State.Deleted;
                }
            }


            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(CurentCaseStage);

            return CurentCaseStage.Id;
        }

        private async Task<Result<Guid>> CreateOnly(AddCaseStageFromSecrterCommand request, PleadingStage pleadingStage, int maxIndex)
        {
            var isFound = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                               .GetAllAsNoTracking(a => a.CaseId == request.addCaseStageFromSecrterRequest.CaseID &&
                                                        a.LKPleadingStageId == request.addCaseStageFromSecrterRequest.PleadingID &&
                                                        a.LkCaseStatusId == request.addCaseStageFromSecrterRequest.LkCaseStatusID &&
                                                        a.CaseStageStatus == CaseStageStatus.Inprogress)
                               .FirstOrDefaultAsync();
            if (isFound != null)
                return Result.Error(new ErrorList(new List<string> { _shareLocalizer["CaseStageIsAlredyFound"] }));
            var code = CodeGeneratorHelper.GenerateCode();

            var newCaseStage = new Domain.Models.CaseModels.CaseStage();
            newCaseStage.CaseId = request.addCaseStageFromSecrterRequest.CaseID;
            newCaseStage.ExectionDocument = request.addCaseStageFromSecrterRequest.ExectionDocument;
            newCaseStage.LKPleadingStageId = request.addCaseStageFromSecrterRequest.PleadingID;
            newCaseStage.LkCaseStatusId = pleadingStage.LKCaseStatusId;
            newCaseStage.IsExecution = pleadingStage.IsExecution;
            newCaseStage.Index = maxIndex + 1;
            newCaseStage.CaseStageStatus = CaseStageStatus.Inprogress;
            newCaseStage.CaseNumber = code;

            if (request.addCaseStageFromSecrterRequest.ExectionDocument == ExectionDocument.File)
            {
                string? filePath = null;
                if (request.addCaseStageFromSecrterRequest.File != null)
                {
                    filePath = await Upload.UploadFileSmartAsync(request.addCaseStageFromSecrterRequest.File, _hosting, $"CaseStageDocs");
                    newCaseStage.FilePath = filePath;
                    newCaseStage.FileName = Upload.GetFileName(request.addCaseStageFromSecrterRequest.File.FileName);
                }
            }
            else
            {
                newCaseStage.JudgmentNumber = request.addCaseStageFromSecrterRequest.GudgeNumber;
            }

            if (request.addCaseStageFromSecrterRequest.Isclaimed == false)
            {
                if (request.addCaseStageFromSecrterRequest.EnemyNewspaper != null)
                {
                    newCaseStage.IsClaimed = false;
                    var caseNewsPaper = new CaseNewsPaper
                    {
                        CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                        SourceType = SourceType.Rival,
                        IsFinished = true,
                        FilePath = await Upload.UploadFileSmartAsync(request.addCaseStageFromSecrterRequest.EnemyNewspaper.EnemyNewspaperFile, _hosting, $"CaseStageDocs"),
                        CaseStageId = newCaseStage.Id
                    };

                    var caseEntity = await _unitOfWork.Repository<Case>().GetAllAsTracking(c => c.Id == request.addCaseStageFromSecrterRequest.CaseID).FirstOrDefaultAsync();

                    var executionRegulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                                                                       .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.PerformanceClaim)
                                                                       .Select(r => new { r.Id, r.NumberOfDays }).FirstOrDefaultAsync();

                    if (executionRegulatoryDuration != null)
                    {
                        var now = DateTime.Now;
                        caseEntity.RegulatoryDurationId = executionRegulatoryDuration.Id;
                        caseEntity.FromRegulatoryDuration = now;
                        caseEntity.ToRegulatoryDuration = now.AddDays((double)executionRegulatoryDuration.NumberOfDays);

                    }
                }
            }

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(newCaseStage);

            return newCaseStage.Id;

        }

    }
}
