using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageSession.Command.UpdateTime
{
    public class UpdateCaseStageSessionTimeCommand :IRequest<Result<UpdateCaseStageSessionTimeResponse>>
    {
        public UpdateCaseStageSessionTimeRequest Request { get; set; }
    }
}
