using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming
{
    public class GetAllCasesCommingRequest : GetAllCasesRequest
    {

        // Row 4
        public Guid? LKCourtTypeId { get; set; }   // المحكمة / اللجنة ناظرة الدعوى
        public Guid? LKLawsuitTypeId { get; set; } // تصنيف الدعوى


        //public string? SummaryOfTheLawsuit { get; set; }        // مختصر منطوق الحكم

        //// Row 5 - Date Ranges
        //public DateTime? RegistrationDateFrom { get; set; }     // تاريخ قيد الدعوى من
        //public DateTime? RegistrationDateTo { get; set; }       // تاريخ قيد الدعوى إلى
        //public DateTime? ObjectionDateFrom { get; set; }        // عام الاعتراض من
        //public DateTime? ObjectionDateTo { get; set; }          // عام الاعتراض إلى

        //// Row 6

    }
}
