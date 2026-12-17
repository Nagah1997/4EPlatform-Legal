namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateLawsuitDetails
{
    public class LawsuitRequestDto
    {
        public Guid? Id { get; set; }
        public string? RequestText { get; set; }
        public bool IsDeleted { get; set; }
    }
}
