using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.TeamExecutionExist
{
    public class IsTeamExecutionExistQuery : IRequest<Result<IsTeamExecutionExistResponse>>
    {
        public IsTeamExecutionExistRequest Request { get; set; }
        public IsTeamExecutionExistQuery(IsTeamExecutionExistRequest request)
        {
            Request = request;
        }

        
    }
}
