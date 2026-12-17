using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseByIdRegulatoryDurationDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public decimal? NumberOfDays { get; set; }
        public RegulatoryDurationType? regulatoryDurationType { get; set; }


    }
}
