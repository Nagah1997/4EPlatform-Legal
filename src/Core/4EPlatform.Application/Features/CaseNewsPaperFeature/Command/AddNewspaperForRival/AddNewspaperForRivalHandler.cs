using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival.Validator;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival
{
    partial class AddNewspaperForRivalHandler : IRequestHandler<AddNewspaperForRivalCommand, Result<AddNewspaperForRivalResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IWebHostEnvironment _hosting;

        public AddNewspaperForRivalHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IWebHostEnvironment hosting)
        {
            _unitOfWork = unitOfWork;
            _stringLocalizer = stringLocalizer;
            _hosting = hosting;
        }
        /// <summary>
        ///  this handler Add Newspaper For Rival and Open a session for this case stage
        /// </summary>
        /// <returns>Task<Result<AddNewspaperForRivalResponse>></returns>
        /// <exception cref="InvalidOperationException"></exception>
        ///
        ///
        public async Task<Result<AddNewspaperForRivalResponse>> Handle(AddNewspaperForRivalCommand request, CancellationToken cancellationToken)
        {
            var validator = new AddNewspaperForRivalValidator(_stringLocalizer);
            var validationResult = await validator.ValidateAsync(request.Request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }
            var PleadindstageEntity = await _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>()
                                                   .GetAllAsTracking( x=> x.pleadingType == pleadingType.Appeal && x.LKCaseStatus.LkCaseStatusType == LkCaseStatusType.Perspective)
                                                   .FirstOrDefaultAsync();
            if (PleadindstageEntity == null)
                return Result.NotFound(_stringLocalizer["NotFound"]);

            var CaseEntity = await _unitOfWork.Repository<Case>()
                                                   .GetAllAsTracking(x => x.Id == request.Request.CaseId)
                                                   .FirstOrDefaultAsync();
            if (CaseEntity == null)
                return Result.NotFound(_stringLocalizer["NotFound"]);

            //if (DateTime.Now >= CaseEntity.ToRegulatoryDuration)
            //    return Result.Unavailable(_stringLocalizer["InvalidRegulatoryDuration"]);

            var previousCaseStage = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                                                     .GetAllAsTracking(x => x.CaseId == request.Request.CaseId
                                                                                             && x.IsExecution == request.Request.IsExecution
                                                                                             && x.CaseStageStatus == CaseStageStatus.Finished)
                                                     .OrderByDescending(x => x.Index)
                                                     .FirstOrDefaultAsync();
            if (previousCaseStage == null)
                return Result.NotFound(_stringLocalizer["NotFoundPreviosCaseStage"]);
           
           // var code = CodeGeneratorHelper.GenerateCode();
            var CaseStageEntity = new Domain.Models.CaseModels.CaseStage()
            {
                IsClaimed = false,
                LKPleadingStageId = PleadindstageEntity.Id,
                IsExecution = request.Request.IsExecution,
                ParentCaseStageId = previousCaseStage.Id,
                CaseId = CaseEntity.Id,
                CaseNumber = request.Request.Code,
                CaseStageStatus= CaseStageStatus.Inprogress,
                LkCaseStatusId = PleadindstageEntity.LKCaseStatusId,
                Index = previousCaseStage.Index + 1
            };

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(CaseStageEntity);
            await _unitOfWork.SaveChangesAsync();

            if (request.Request.IsExecution == true)
            {
                var RegularDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                                                       .GetAllAsNoTracking(x => x.regulatoryDurationType == RegulatoryDurationType.ObjectionPeriod)
                                                       .FirstOrDefaultAsync();
                if (RegularDuration == null)
                    return Result.NotFound(_stringLocalizer["NotFound"]);

                CaseStageEntity.RegulatoryDurationId = RegularDuration.Id;
            }

            PleadindstageEntity.CaseStages.Add(CaseStageEntity);
            await _unitOfWork.Repository<Domain.Models.LookUps.PleadingStage>().UpdateAsync(PleadindstageEntity);

            var Session = new Domain.Models.SessionModels.CaseStageSession
            {
                CaseStageId = CaseStageEntity.Id,
                SessionDate = request.Request.SessionDate,
                SessionTime = request.Request.SessionTime,
                JudgementName = request.Request.JudgeName,
                DateExchangeMemo = request.Request.DateExchangeMemo,
                sessionStatus = SessionStatus.InProgress,
                SourceType = SourceType.Rival,
            };
            await _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>().AddAsync(Session);
            await _unitOfWork.SaveChangesAsync();

            var LegalStudyTeamMember = CaseEntity.CaseTeamMembers
                .Where(x => x.TeamMemberType == TeamMemberType.LegalStudy
                            && x.IsActive == true
                            && x.teamMemberChangeType == TeamMemberChangeType.Main
                            && (request.Request.IsExecution
                                ? x.StageTeamMemberType != StageTeamMemberType.Pleading
                                : x.StageTeamMemberType != StageTeamMemberType.Execution))
                .FirstOrDefault();

            if (LegalStudyTeamMember is null)
                return Result.NotFound(_stringLocalizer["LegalStudyNotFound"]);

            LegalStudyTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
            await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(LegalStudyTeamMember);

            var filePath = await Upload.UploadFileSmartAsync(request.Request.Attachment, _hosting, "CaseStageDocs");
            var NewspaperForRival = new CaseNewsPaper
            {
                CaseId = request.Request.CaseId,
                CaseStageId = CaseStageEntity.Id,
                CaseStageSessionId = Session.Id,
                FilePath = filePath,
                SourceType = SourceType.Rival,
                CaseNewsPaperType = CaseNewsPaperType.NewPaper,
                CaseTeamMemberId = LegalStudyTeamMember.Id,
                CaseStatus = CaseStatus.UnderStudy
            };

            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewspaperForRival);

            previousCaseStage.CaseStageStatus = CaseStageStatus.Finished;
            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().UpdateAsync(previousCaseStage);

            //CaseEntity.RegulatoryDurationId = null;
            //CaseEntity.ToRegulatoryDuration = null;
            //CaseEntity.FromRegulatoryDuration = null;
            UpateCaseStatusAndUpatePleadingOrExecutionStatus(CaseEntity, request.Request.IsExecution);
            await ApplyReceivingRulingDurationAsync(CaseEntity);

            await _unitOfWork.Repository<Domain.Models.CaseModels.Case>().UpdateAsync(CaseEntity);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(new AddNewspaperForRivalResponse { NewspaperId = NewspaperForRival.Id }, _stringLocalizer["AddedSuccessfully"]);

        }

        private static void UpateCaseStatusAndUpatePleadingOrExecutionStatus(Case @case, bool IsExecution)
        {
            if (IsExecution)
                @case.ExecutionStatus = ExecutionStatus.AwaitingSession;
            else
                @case.PleadingStatus = PleadingStatus.AwaitingSession;


            @case.CaseStatus = CaseStatus.UnderFollowUp;
        }
        private async Task ApplyReceivingRulingDurationAsync(Case @case)
        {
            var duration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync();

            if (duration is null) return;

            @case.RegulatoryDurationId = duration.Id;
            @case.FromRegulatoryDuration = @case.FromRegulatoryDuration;
            @case.ToRegulatoryDuration = DateTime.Now.AddDays((double)duration.NumberOfDays);
        }

    }
}
