using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class PleadingCaseStageDto
    {
        public Guid? Id { get; set; }
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public pleadingType? pleadingType { get; set; }
        public bool? IsExecution { get; set; } = false; // تحديد فريق العمل ترافع ام تنفيذ عندادخال فريق العمل
        public LkCaseStatusDto? LkCaseStatus { get; set; }
        public PleadingData? pleadingData { get; set; } //نوع بيانات 

    }
}
