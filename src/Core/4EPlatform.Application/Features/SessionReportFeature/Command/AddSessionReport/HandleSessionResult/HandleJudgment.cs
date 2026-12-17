using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.LookUps;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult
{
    /// <summary>
    /// Handles the Judgment session result.
    /// Branches by PleadingStage.pleadingType:
    ///   - Elementary / ElementaryBack / ElementaryPetition → HandleElementaryJudgment
    ///   - Appeal / AppealBack / AppealPetition             → HandleAppealJudgment
    ///   - High                                             → HandleHighJudgment
    /// Common to all branches:
    ///   - Closes the current CaseStage.
    ///   - Sets PleadingStatus / ExecutionStatus to finished.
    ///   - Applies RegulatoryDuration (ReceivingRuling).
    ///   - Switches active team member roles based on new CaseStatus.
    /// </summary>
    public class HandleJudgment : IHandleSessionResult
    {
        private readonly IUnitOfWork _unitOfWork;

        public HandleJudgment(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandleAsync(
            AddSessionReportRequest request,
            Domain.Models.CaseModels.CaseStage caseStage,
            Case @case,
            Domain.Models.SessionModels.CaseStageSession oldSession,
            bool IsAdd,
            Guid ? sessionReportId,
            CancellationToken cancellationToken)
        {
            var judgmentReq = request.judgmentRequest;
            //if (judgmentReq is null)
            //    return Result.Error("judgmentRequest is required when SessionResult = Judgment.");

            var pleadingStage = await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(p => p.Id == caseStage.LKPleadingStageId)
                .FirstOrDefaultAsync(cancellationToken);

            if (pleadingStage is null)
                return Result.Error("PleadingStage not found for the current CaseStage.");

            // ── Shared: close stage & apply regulatory duration ───────────────────
            CloseCaseStage(caseStage);
            await ApplyReceivingRulingDurationAsync(@case, IsAdd, cancellationToken);

            UpatePleadingOrExecutionStatus(@case, caseStage);

            // ── Branch by pleading type ───────────────────────────────────────────
            var handleResult = pleadingStage.pleadingData switch
            {
                PleadingData.Elementary or PleadingData.Execution => HandleElementaryJudgment(judgmentReq, @case),

                PleadingData.Appeal => await HandleAppealJudgmentAsync(judgmentReq, @case, caseStage),

                PleadingData.High => await HandleHighJudgmentAsync(judgmentReq, @case, caseStage),

                _ => Result.Error($"Unsupported pleadingType '{pleadingStage.pleadingType}' for judgment handling.")
            };

            if (handleResult.IsError()) return handleResult;

            return Result.Success();
        }

        // Branch handlers 
        private static Result HandleElementaryJudgment(JudgmentRequest judgmentReq, Case @case)
        { 
            @case.CaseStatus = CaseStatus.AwaitingJudgmentCopy;

            return Result.Success();
        }

        private async Task<Result> HandleAppealJudgmentAsync(
            JudgmentRequest judgmentReq, Case @case,Domain.Models.CaseModels.CaseStage caseStage)
        {
            if (judgmentReq.JudmentStatus == JudgmentStatus.ReturnPleading)
            {
                var result = await OpenNextCaseStageAsync(@case,caseStage, pleadingType.ElementaryBack);
                UpateCaseStatusAndUpatePleadingOrExecutionStatus(@case, caseStage);
                if (result.IsError()) return result;
            }
            else
            {
                @case.CaseStatus = CaseStatus.AwaitingJudgmentCopy;
            }

            return Result.Success();
        }

     
        private async Task<Result> HandleHighJudgmentAsync(
            JudgmentRequest judgmentReq,Case @case,Domain.Models.CaseModels.CaseStage caseStage)
        {
            if (judgmentReq.JudmentStatus == JudgmentStatus.ReturnPleading)
            {
                var result = await OpenNextCaseStageAsync(@case,caseStage, pleadingType.AppealBack);
                UpateCaseStatusAndUpatePleadingOrExecutionStatus(@case, caseStage);
                if (result.IsError()) return result;
            }
            else
            {
                @case.CaseStatus = CaseStatus.AwaitingJudgmentCopy;
            }

            return Result.Success();
        }
      

        private static void CloseCaseStage(Domain.Models.CaseModels.CaseStage caseStage)
        {
            caseStage.CaseStageStatus = CaseStageStatus.Finished;
            caseStage.FinishedDate = DateTime.Now;
        }

        private static void UpatePleadingOrExecutionStatus(Case @case, Domain.Models.CaseModels.CaseStage caseStage)
        {
            if (caseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.verdictPronounced;
            else
                @case.PleadingStatus = PleadingStatus.verdictPronounced;
        }

        private async Task ApplyReceivingRulingDurationAsync(Case @case, bool IsAdd, CancellationToken cancellationToken)
        {
            var duration = await _unitOfWork.Repository<RegulatoryDuration>()
                .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ReceivingRuling
                                      && r.State == State.NotDeleted)
                .FirstOrDefaultAsync(cancellationToken);

            if (duration is null) return;

            @case.RegulatoryDurationId = duration.Id;
            @case.FromRegulatoryDuration = IsAdd ? DateTime.Now : @case.FromRegulatoryDuration;
            @case.ToRegulatoryDuration = DateTime.Now.AddDays((double)duration.NumberOfDays);
        }


        private async Task<Result> OpenNextCaseStageAsync(Case @case, Domain.Models.CaseModels.CaseStage parentStage, pleadingType targetType)
        {
            var nextPleadingStage = await _unitOfWork.Repository<PleadingStage>()
                .GetAllAsNoTracking(p => p.pleadingType == targetType)
                .FirstOrDefaultAsync();

            if (nextPleadingStage is null)
                return Result.Error($"PleadingStage of type '{targetType}' not found.");
            var code = CodeGeneratorHelper.GenerateCode();
            var newStage = new Domain.Models.CaseModels.CaseStage
            {
                CaseId = parentStage.CaseId,
                LKPleadingStageId = nextPleadingStage.Id,
                LkCaseStatusId = nextPleadingStage.LKCaseStatusId,
                IsExecution = parentStage.IsExecution,
                IsClaimed = parentStage.IsClaimed,
                CaseStageStatus = CaseStageStatus.Inprogress,
                Index = (parentStage.Index ?? 0) + 1,
                ParentCaseStageId = null,
                CaseNumber = code
            };

            await _unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>().AddAsync(newStage);
            return Result.Success();
        }

        private static void UpateCaseStatusAndUpatePleadingOrExecutionStatus(Case @case, Domain.Models.CaseModels.CaseStage CaseStage)
        {
            if (CaseStage.IsExecution)
                @case.ExecutionStatus = ExecutionStatus.NoAction;
            else
                @case.PleadingStatus = PleadingStatus.NoAction;


            @case.CaseStatus = CaseStatus.UnderFollowUp;
        }
    }
}
