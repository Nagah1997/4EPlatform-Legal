namespace _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByNewsPaperIds
{
    public class GetCaseStageByNewsPaperIdsRequest
    {
        public Guid? CaseId { get; set; }

        public bool? IsExecution { get; set; }

        /// <summary>
        /// The list of newspaper IDs to include in the response.
        /// Only newspapers whose ID appears in this list will be returned
        /// inside each stage's CaseNewsPapers, session CaseNewsPapers,
        /// and CourtReply collections.
        /// </summary>
        public List<Guid> NewsPaperIds { get; set; } = new();
    }
}
