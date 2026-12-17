using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseNumbersDto
    {
        public string? CaseNumber { get; set; }
        public int? Index { get; set; }
        public CaseStageStatus CaseStageStatus { get; set; }
        public PleadingData? PleadingData { get; set; }
    }
}
