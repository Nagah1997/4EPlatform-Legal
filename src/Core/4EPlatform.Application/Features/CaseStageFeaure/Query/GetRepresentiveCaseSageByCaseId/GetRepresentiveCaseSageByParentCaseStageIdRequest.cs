using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetRepresentiveCaseSageByCaseId
{
    public class GetRepresentiveCaseSageByParentCaseStageIdRequest 
    {
        public Guid ParentCaseStageId { get; set; }

        
        public bool? IsExecution { get; set; }

    }
}
