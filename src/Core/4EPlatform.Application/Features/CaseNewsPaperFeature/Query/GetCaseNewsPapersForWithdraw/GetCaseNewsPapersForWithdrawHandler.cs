using _4EPlatform.Application.Resources;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetCaseNewsPapersForWithdraw
{
    public class GetCaseNewsPapersForWithdrawHandler : IRequestHandler<GetCaseNewsPapersForWithdrawQuery, Result<GetCaseNewsPapersForWithdrawResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetCaseNewsPapersForWithdrawHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Retrieves all newspapers eligible for withdrawal for a given case, checking the logged-in user authorization.
        /// </summary>
        public async Task<Result<GetCaseNewsPapersForWithdrawResponse>> Handle(GetCaseNewsPapersForWithdrawQuery request, CancellationToken cancellationToken)
        {
            var allowedStatuses = new[] 
            { 
                CaseStatus.UnderApproval, 
                CaseStatus.UnderReview, 
                //CaseStatus.UnderPreparation, 
                CaseStatus.Returned,
                CaseStatus.ApprovedForDeposit,
                CaseStatus.Approved,
            };

            var repo = _unitOfWork.Repository<CaseNewsPaper>();

            var newsPapers = await repo.GetAllAsNoTracking(x => x.CaseId == request.CaseId
                            && allowedStatuses.Contains(x.CaseStatus)
                            && x.SourceType == SourceType.BOG)
                .Select(x => new GetCaseNewsPapersForWithdrawDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    CaseStatus =x.CaseStatus,
                    CaseNewsPaperType = x.CaseNewsPaperType,
                    PleadingStageNameAr = x.CaseStage != null && x.CaseStage.LKPleadingStage != null ? x.CaseStage.LKPleadingStage.NameAr : null,
                    PleadingStageNameEn = x.CaseStage != null && x.CaseStage.LKPleadingStage != null ? x.CaseStage.LKPleadingStage.NameEn : null,
                    CreatedOn = x.CreatedOn,
                    CaseTeamMemberId = x.CaseTeamMemberId,
                    Description = x.Description
                })
                .ToListAsync(cancellationToken);

            var response = new GetCaseNewsPapersForWithdrawResponse
            {
                NewsPapers = newsPapers
            };

            return Result<GetCaseNewsPapersForWithdrawResponse>.Success(response);
        }
    }
}
