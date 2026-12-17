namespace _4EPlatform.Application.Features.CaseFeatures.Query.DynmaicCase
{
    public class DynamicCaseQuery : IRequest<Result<DynamicCaseDto>>
    {

        public Guid CaseId { get; set; }

        public Guid? CaseStageId { get; set; } // Optional: If you want to filter by a specific case stage

        public Guid? casenewspaperID { get; set; } // Optional: If you want to filter by a specific case newspaper
    }
}
