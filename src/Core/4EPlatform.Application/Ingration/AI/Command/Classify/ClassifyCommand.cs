using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Classify
{
    public record ClassifyCommand(
       ClassifyRequest Request,
       Guid ReferenceId
   ) : IRequest<Result<SmartAiResponse>>;
}
