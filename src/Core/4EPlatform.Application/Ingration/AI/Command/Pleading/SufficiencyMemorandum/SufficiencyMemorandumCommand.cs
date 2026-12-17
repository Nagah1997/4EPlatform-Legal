using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.SufficiencyMemorandum
{
    public record SufficiencyMemorandumCommand(
        SufficiencyMemorandumRequest Request,
        Guid ReferenceId
    ) : IRequest<Result<SmartAiResponse>>;
}
