using _4EPlatform.Application.Features.CaseStage.Query.GetCompleteStage;
using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseStage.Query.GetCompleteStage
{
    public class GetCompleteStageQuery : IRequest<Result<GetCompleteStageResponse>>
    {
        public Guid CaseId { get; set; }

        public Guid PleadingStageId { get; set; }

        public GetCompleteStageQuery(Guid caseId, Guid pleadingStageId)
        {
            CaseId = caseId;
            PleadingStageId = pleadingStageId;
        }
    }
}