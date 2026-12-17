namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddHighNewspaperForRival
{
    public class AddHighNewspaperForRivalRequest
    {
        public Guid CaseId { get; set; }
        public Guid? CourtAreaId { get; set; }
        public DateTime SessionDate { get; set; }
        public TimeSpan SessionTime { get; set; }
        public DateTime? DateExchangeMemo { get; set; }// تاريخ انتهاء تبادل المذكرات  
        public bool IsExecution { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? JudgeName { get; set; }
        public IFormFile Attachment { get; set; }
      
        [ScriptEditorAttribute]
        public string? FieldContained { get; set; } // الحقول الموجودة في الصحيفة
        [PreventInjection(allowNewLines: true)]
        public string? Code { get; set; } // رقم الدعوى

    }
}
