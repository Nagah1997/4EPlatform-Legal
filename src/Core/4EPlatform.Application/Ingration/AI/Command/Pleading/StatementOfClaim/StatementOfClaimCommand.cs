using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.Pleading.StatementOfClaim
{
    public record StatementOfClaimCommand(
        StatementOfClaimRequest Request,
        Guid ReferenceId
    ) : IRequest<Result<SmartAiResponse>>;
}
