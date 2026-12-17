namespace _4EPlatform.Application.Features.Attachmets.Query.GetAllRelatedAttachmentsByCaseId
{
    public class GetAllRelatedAttachmentsByCaseIdQuery : IRequest<Result<GetAllRelatedAttachmentsByCaseIdResponse>>
    {
        public Guid CaseId { get; set; }
         public GetAllRelatedAttachmentsByCaseIdRequest Request { get; set; }
    }
}
