using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using System;

namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.PassingCaseNewsPaperByStudy
{
    public class PassingCaseNewsPaperByStudyRequest
    {
        public Guid CaseNewsPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }
        
        [ScriptEditor]
        public string? Description { get; set; }
        public Guid TeamMemberId { get; set; }

        public List<UpdateCaseNewsPaperDepartmentRequestDto>? UpdateCaseNewsPaperDepartmentRequestDtos { get; set; } = new List<UpdateCaseNewsPaperDepartmentRequestDto>();

    }
}
