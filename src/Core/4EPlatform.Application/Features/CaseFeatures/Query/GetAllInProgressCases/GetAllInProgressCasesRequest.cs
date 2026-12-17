using _4EPlatform.Application.Features.CaseFeatures.Query.ParentClass;

namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetAllInProgressCases
{
    public class GetAllInProgressCasesRequest : GetAllCasesRequest
    {
        public Guid? LKLawsuitTypeId { get; set; } //نوع الدعوة 
        public List<Guid>? LitigantIdId { get; set; } = new(); //الخصوم 
        public Guid? LKCourtTypeId { get; set; }   // المحكمة / اللجنة ناظرة الدعوى
    }
}
