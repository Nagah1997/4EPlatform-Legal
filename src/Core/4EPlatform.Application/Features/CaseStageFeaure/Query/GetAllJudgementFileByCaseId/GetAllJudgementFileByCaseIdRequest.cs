using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetAllJudgementFileByCaseId
{
    public class GetAllJudgementFileByCaseIdRequest 
    {
        public Guid CaseId { get; set; }

    }
}
