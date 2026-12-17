using _4EPlatform.Application.Features.CaseStageFeaure.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using Microsoft.AspNetCore.Http;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.ClaimPerformance
{
    public class SubmitPerformanceClaimHandler : IRequestHandler<ClaimPerformanceCommand, Result<SubmitPerformanceClaimResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> shareLocalizer;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly Guid _loggedInUserId;

        public SubmitPerformanceClaimHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> shareLocalizer,
            ILoginUserValidation loginUserValidation,
            ITeamMemberRefeeral teamMemberReferral, IHttpContextAccessor httpContextAccessor)
        {
            this.unitOfWork = unitOfWork;
            this.shareLocalizer = shareLocalizer;
            this.loginUserValidation = loginUserValidation;
            _teamMemberReferral = teamMemberReferral;
            _loggedInUserId = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        }

        /// <summary>
        /// Handles the ClaimPerformance command for a specific CaseStage.
        /// Validates the request, ensures the stage is an execution stage (IsExecution == true),
        /// then records a CaseReferral and a History entry (Action = ClaimPerformance).
        /// Note: CaseStage does NOT have an IsFinished property — confirm with lead if this should be added.
        /// </summary>

        public async Task<Result<SubmitPerformanceClaimResponse>> Handle(ClaimPerformanceCommand request, CancellationToken cancellationToken)
        {
            var validator = new SubmitPerformanceClaimValidation(unitOfWork, shareLocalizer, loginUserValidation);
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<SubmitPerformanceClaimResponse>.Error(new ErrorList(errors));
            }

            var caseStage = await unitOfWork.Repository<Domain.Models.CaseModels.CaseStage>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseStageId)
                .Include(x => x.Case)
                .FirstOrDefaultAsync(cancellationToken);

            if (!caseStage.IsExecution)
                return Result<SubmitPerformanceClaimResponse>.Error(shareLocalizer["CaseStageMustBeExecution"]);

            caseStage.CaseStageStatus = CaseStageStatus.Finished;
            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(caseStage.CaseId.Value);
           
            if (request.Request.Code != null)
                caseStage.CaseNumber = request.Request.Code;
            
            await unitOfWork.Repository<Case>().UpdateAsync(caseStage.Case);

            await unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
            {
                CaseId = caseStage.CaseId.Value,
                Note = request.Request.Note,
                MemberAction = MemberAction.Referral,
                UserId = null,
                TeamMemberType = null,
                FreomTeammemberType = CurentMemberReferral,
                CreatedBy =_loggedInUserId,
                CreatedOn = DateTime.Now,
            });

            await unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseStageId = caseStage.Id,
                CaseId = caseStage.CaseId,
                Note = request.Request.Note,
                Action = HistoryAction.ClaimPerformance,
                ToTeamMemberId = null,
                FromMemberType = null
            });

            var NewCaseStageExecution = new CaseStageExecution()
            {
                CaseStageId = caseStage.Id,
                IsExecution = true,
            };
            await unitOfWork.Repository<CaseStageExecution>().AddAsync(NewCaseStageExecution);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitAsync();

            return Result<SubmitPerformanceClaimResponse>.Success(
                new SubmitPerformanceClaimResponse(),
                shareLocalizer["ClaimPerformanceSuccess"]);
        }
    }
}

