using _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId;
namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByNewsPaperIds
{
    public class GetAllRelatedAttachmentsByNewsPaperIdsQuery : IRequest<Result<GetAllRelatedAttachmentsByCaseIdResponse>>
    {
        public GetAllRelatedAttachmentsByNewsPaperIdsRequest Request { get; set; }

        public GetAllRelatedAttachmentsByNewsPaperIdsQuery(GetAllRelatedAttachmentsByNewsPaperIdsRequest request)
        {
            Request = request;
        }
    }
}
