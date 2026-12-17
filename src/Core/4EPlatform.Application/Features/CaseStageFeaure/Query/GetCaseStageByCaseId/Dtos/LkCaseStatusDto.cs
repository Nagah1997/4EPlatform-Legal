using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos
{
    public class LkCaseStatusDto
    {
        public string? NameAr { get; set; }
        public string? NameEn { get; set; }
        public bool? IsHaveSession { get; set; } = false; // هل الحالة لها جلسات ام لا
        public PleadingStatus? PleadingStatus { get; set; } // حالة المرافعة
        public ExecutionStatus? ExecutionStatus { get; set; } // حالة التنفيذ
        public LkCaseStatusType? LkCaseStatusType { get; set; }

    }
}
