using _4EPlatform.Application.BCoreSmart;
using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Command.SmartReview
{
    public record SmartReviewCommand(
     SmartReviewRequest Request,
     Guid ReferenceId
 ) : IRequest<Result<SmartAiResponse>>;
}
