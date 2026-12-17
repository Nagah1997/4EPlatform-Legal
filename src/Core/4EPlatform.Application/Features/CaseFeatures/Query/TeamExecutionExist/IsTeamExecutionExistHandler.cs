using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.Proto;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.TeamExecutionExist
{
    public class IsTeamExecutionExistHandler : IRequestHandler<IsTeamExecutionExistQuery, Result<IsTeamExecutionExistResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        public IsTeamExecutionExistHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }
        /// <summary>
        /// Checks whether the execution team has been formed for the case — i.e., whether an execution stage exists
        /// but no non-LegalRepresentor execution team member has been assigned yet.
        /// </summary>
        public async Task<Result<IsTeamExecutionExistResponse>> Handle(IsTeamExecutionExistQuery request, CancellationToken cancellationToken)
        {
            bool isExist =  await _unitOfWork.Repository<Case>().GetAllAsNoTracking(x=>x.Id == request.Request.CaseId && 
                                                                                             x.CaseStages.Any(cs=>cs.IsExecution == true)
                                                                                             && !x.CaseTeamMembers.Any(x=> (x.StageTeamMemberType == StageTeamMemberType.Execution || x.StageTeamMemberType == StageTeamMemberType.All)
                                                                                                                                                            && 
                                                                                                                                    (x.TeamMemberType != TeamMemberType.LegalRepresntor)))
                                                                .AnyAsync(cancellationToken);

            return Result<IsTeamExecutionExistResponse>.Success(new IsTeamExecutionExistResponse { IsExist = isExist });
        }
    }
}
