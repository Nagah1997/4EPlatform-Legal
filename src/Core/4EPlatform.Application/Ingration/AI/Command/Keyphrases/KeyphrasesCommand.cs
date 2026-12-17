using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Keyphrases
{
    public record KeyphrasesCommand(
       KeyphrasesRequest Request,
       Guid ReferenceId
   ) : IRequest<Result<SmartAiResponse>>;
}
