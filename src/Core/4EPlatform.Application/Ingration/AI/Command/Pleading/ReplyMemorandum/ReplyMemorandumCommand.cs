using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.ReplyMemorandum
{
    public record ReplyMemorandumCommand(
        ReplyMemorandumRequest Request,
        Guid ReferenceId
    ) : IRequest<Result<SmartAiResponse>>;
}
