using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId
{
    public class GetCaseStageByCaseIdRequest 
    {
        public Guid? CaseId { get; set; }

        
        public bool? IsExecution { get; set; }

    }
}
