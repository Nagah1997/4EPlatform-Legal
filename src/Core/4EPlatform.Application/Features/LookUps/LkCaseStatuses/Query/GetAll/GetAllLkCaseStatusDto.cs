using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.LookUps.LkCaseStatuses.Query.GetAll
{
    public class GetAllLkCaseStatusDto
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public bool IsHaveSession { get; set; } // هل الحالة لها جلسات ام لا
        public PleadingStatus PleadingStatus { get; set; } // حالة المرافعة
        public DateTime CreateOn { get; set; }
    }
}
