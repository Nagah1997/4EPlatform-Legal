using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.DeleteCaseSatge
{
    public class DeleteCaseStageCommand:IRequest<Result<DeleteCaseStageResponse>>
    {
        public DeleteCaseStageRequest Request { get; set; }

        public DeleteCaseStageCommand(DeleteCaseStageRequest request)
        {
            Request = request;
        }
    }
}
