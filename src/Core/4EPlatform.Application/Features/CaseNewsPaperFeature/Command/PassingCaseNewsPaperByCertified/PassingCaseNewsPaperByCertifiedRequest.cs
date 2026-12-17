using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByCertified
{
    public class PassingCaseNewsPaperByCertifiedRequest
    {
        public Guid CaseNewsPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]

        public string? Note { get; set; }
      
        [ScriptEditor]
        public string? Description { get; set; }
        //   public RequsetCaseStatus TargetStatus { get; set; }

        public Guid TeamMemberId { get; set; }

        public List<UpdateCaseNewsPaperDepartmentRequestDto>? UpdateCaseNewsPaperDepartmentRequestDtos { get; set; } = new List<UpdateCaseNewsPaperDepartmentRequestDto>();

    }

    //public enum RequsetCaseStatus
    //{
    //    Approved = CaseStatus.Approved,
    //    ApprovedForDeposit = CaseStatus.ApprovedForDeposit
    //}
}
