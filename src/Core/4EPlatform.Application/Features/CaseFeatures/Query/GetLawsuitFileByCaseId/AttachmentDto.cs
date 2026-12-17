namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetLawsuitFileByCaseId
{
    public class AttachmentDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public bool IsAttachmentMain { get; set; }
    }
}
