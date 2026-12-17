using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseTap
{
    public class GetCaseTapHandler : IRequestHandler<GetCaseTapQuery, Result<GetCaseTapResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IStringLocalizer<SharedResource> stringLocalizer;
        private readonly Guid _loggedIn;

        public GetCaseTapHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer, IHttpContextAccessor httpContext)
        {
            this.unitOfWork = unitOfWork;
            this.stringLocalizer = stringLocalizer;
            _loggedIn = LoggedInUserProvider.GetLoggedInUserId(httpContext);
            
        }
        /// <summary>
        /// Returns the active tab index for a case based on the logged-in user's current status:
        /// 0 = InProgress, 1 = InProgress but not current handler, 2 = Archived.
        /// </summary>
        public async Task<Result<GetCaseTapResponse>> Handle(GetCaseTapQuery request, CancellationToken cancellationToken)
        {
            var Case = await unitOfWork.Repository<Case>().GetAllAsNoTracking(x => x.Id == request.Request.CaseId)
                                                          .Include(x => x.CaseTeamMembers.Where(t => t.IsActive && t.teamMemberChangeType == TeamMemberChangeType.Main))
                                                          .Include(x => x.CaseNewsPapers.Where(x => x.CaseTeamMemberId == _loggedIn))
                                                          .FirstOrDefaultAsync();
            if (Case == null)
                return Result.NotFound(stringLocalizer["CaseNotFound"]);

            var Res = new GetCaseTapResponse();
            if (Case.CaseStatus == CaseStatus.Archived)
            {
                Res.Tap = 2;
               
            }
            else if(Case.CaseTeamMembers.Any(x=>x.UserId == _loggedIn && x.CaseMemberProgress == CaseMemberProgress.InProgress))
            {
                Res.Tap = 0;
            }
            else
            {
                Res.Tap = 1;
            }
            return Result<GetCaseTapResponse>.Success(Res);
        }
    }
}
