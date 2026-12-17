namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Command.DeleteMemo
{

    public class DeleteMemoCommand : IRequest<Result<DeleteMemoResponse>>
    {
        public Guid Id { get; set; }
    }
}
