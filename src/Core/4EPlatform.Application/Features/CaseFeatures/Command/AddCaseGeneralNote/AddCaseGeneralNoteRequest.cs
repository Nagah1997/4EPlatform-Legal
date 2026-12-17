namespace _4EPlatform.Application.Features.CaseFeatures.Command.AddCaseGeneralNote
{
    public class AddCaseGeneralNoteRequest
    {
        public Guid CaseId { get; set; }
        public string Note { get; set; }
    }
}
