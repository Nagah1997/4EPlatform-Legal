using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.ImplementationFeatures.Query.ParentClass;
using _4EPlatform.Application.Features.pleadingFeatures.Query.ParentClass;
using _4EPlatform.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.ImplementationFeatures.Query.GetAllCommingImplementation
{
    public class GetAllImplementationCommingRequest : GetAllImplementationRequest
    {
        public Guid? CategoryId { get; set; }              // تصنيف الدعوى

        // Row 4
        public Guid? LKCourtTypeId { get; set; }                // المحكمة / اللجنة ناظرة الدعوى
        public Guid? LKCaseDirectionId { get; set; }            // جهة التقاضي
        //public string? SummaryOfTheLawsuit { get; set; }        // مختصر منطوق الحكم

        //// Row 5 - Date Ranges
        //public DateTime? RegistrationDateFrom { get; set; }     // تاريخ قيد الدعوى من
        //public DateTime? RegistrationDateTo { get; set; }       // تاريخ قيد الدعوى إلى
        //public DateTime? LawsuitDateFrom { get; set; }          // عام الدعوى من
        //public DateTime? LawsuitDateTo { get; set; }            // عام الدعوى إلى
        //public DateTime? ObjectionDateFrom { get; set; }        // عام الاعتراض من
        //public DateTime? ObjectionDateTo { get; set; }          // عام الاعتراض إلى

        //// Row 6
        //public DateTime? JudgmentDateFrom { get; set; }         // تاريخ الحكم من
        //public DateTime? JudgmentDateTo { get; set; }           // تاريخ الحكم إلى
        //public DateTime? AppealDateFrom { get; set; }           // عام الاستئناف من
        //public DateTime? AppealDateTo { get; set; }             // عام الاستئناف إلى
    }
}
