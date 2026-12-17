using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.AppealObjection
{
    public record AppealObjectionCommand(
        AppealObjectionRequest Request,
        Guid ReferenceId
    ) : IRequest<Result<SmartAiResponse>>;
}
