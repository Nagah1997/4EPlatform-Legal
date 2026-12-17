using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseIdForHiostry
{
    public class GetCaseStageByCaseIdForHiostryRequest 
    {
        public Guid? CaseId { get; set; }

        
        public bool? IsExecution { get; set; }

    }
}
