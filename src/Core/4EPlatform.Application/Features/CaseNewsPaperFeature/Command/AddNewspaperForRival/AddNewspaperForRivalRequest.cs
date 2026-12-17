using _4EPlatForm.Infrastrucure.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddNewspaperForRival
{
    public class AddNewspaperForRivalRequest
    {
        public Guid CaseId { get; set; }
        public Guid? CourtAreaId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        public bool IsExecution {  get; set; }
           
        [PreventInjection(allowNewLines: true)]
        public string? JudgeName { get; set; }
        public IFormFile Attachment { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } // رقم الدعوى
    }

   
}
