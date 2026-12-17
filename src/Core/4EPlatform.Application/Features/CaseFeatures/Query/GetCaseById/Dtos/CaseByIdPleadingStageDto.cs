using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos
{
    public class CaseByIdPleadingStageDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public pleadingType? pleadingType { get; set; }
        public PleadingData? pleadingData { get; set; } //نوع بيانات 
        public bool? IsExecution { get; set; } // تحديد فريق العمل ترافع ام تنفيذ عندادخال فريق العمل

    }
}
