using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class CaseStageSessionDto
    {
        public Guid Id { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }
        public string? Reason { get; set; }
        public SessionStatus sessionStatus { get; set; }
        public Guid CaseStageId { get; set; }
        public SourceType SourceType { get; set; }
        public SessionReportDto? SessionReport { get; set; }
        public List<CaseStageSessionAttachmentGroupDto>? CaseStageSessionAttachments { get; set; } = new List<CaseStageSessionAttachmentGroupDto>();
        public List<CaseNewsPaperDto>? CaseNewsPapers { get; set; } = new();

    }
}
