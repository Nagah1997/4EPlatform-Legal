using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Brief
{
    public record BriefCommand(
       BriefRequest Request,
       Guid ReferenceId
   ) : IRequest<Result<SmartAiResponse>>;
}
