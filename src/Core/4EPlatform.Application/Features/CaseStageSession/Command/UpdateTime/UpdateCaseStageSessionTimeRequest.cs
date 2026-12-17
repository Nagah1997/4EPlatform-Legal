using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseStageSession.Command.UpdateTime
{
    public class UpdateCaseStageSessionTimeRequest 
    {
        public Guid SessionId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        [PreventInjection(allowNewLines: true)]
        public string Reason { get; set; } // سبب تأجيل الجلسة
    }
}
