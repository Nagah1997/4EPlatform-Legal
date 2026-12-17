using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.DeleteCaseSatge
{
    public class DeleteCaseStageRequest
    {
        public Guid CaseStageId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Reason { get; set; }
    }
}
