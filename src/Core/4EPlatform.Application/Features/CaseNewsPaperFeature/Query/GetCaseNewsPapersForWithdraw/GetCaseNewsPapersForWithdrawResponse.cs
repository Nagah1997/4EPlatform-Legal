using System;
using System.Collections.Generic;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetCaseNewsPapersForWithdraw
{
    public class GetCaseNewsPapersForWithdrawResponse
    {
        public List<GetCaseNewsPapersForWithdrawDto> NewsPapers { get; set; } = new List<GetCaseNewsPapersForWithdrawDto>();
    }

    public class GetCaseNewsPapersForWithdrawDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public CaseStatus CaseStatus { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public string? PleadingStageNameAr { get; set; }
        public string? PleadingStageNameEn { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? CaseTeamMemberId { get; set; }
        public string? Description { get; set; }
    }
}
