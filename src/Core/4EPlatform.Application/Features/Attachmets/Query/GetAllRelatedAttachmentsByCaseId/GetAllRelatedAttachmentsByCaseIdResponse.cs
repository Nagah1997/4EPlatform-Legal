using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId
{
    public class GetAllRelatedAttachmentsByCaseIdResponse : ResponsePagination
    {
        public List<GetAllRelatedAttachmentsByCaseIdDto> CaseAttachments { get; set; } = new();
        public List<CaseStageDto> CaseStages { get; set; } = new();
    }
}
