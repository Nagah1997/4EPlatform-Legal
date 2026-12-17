namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateLawsuitDetails
{
    public class UpdateCaseLawsuitDetailsRequest
    {
        public Guid CaseId { get; set; }
        public string? SummaryOfTheLawsuit { get; set; } // موضوع الدعوى
        public string? LawsuitDescription { get; set; } // وصف الدعوى
        public string? Attribution { get; set; } // الأسانيد
        public List<LawsuitRequestDto>? LawsuitRequests { get; set; } // الطلبات
    }
}
