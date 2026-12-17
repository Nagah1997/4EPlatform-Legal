using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllComming;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetAllInProgressCases;
using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById;
using _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetById;
using _4EPlatform.Application.Features.CaseHistoryFeature.Query.GetCaseHistoryByCaseId;
using _4EPlatform.Application.Features.LookUps.PleadingStages.Query.GetAllByCaseStage;
using Elasticsearch.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseHistory
{

    /// <summary>
    /// API Controller for retrieving historical activity logs and document revisions of legal cases.
    /// </summary>
    public class CaseHistoryController : BaseController
    {
        private IMediator _mediator;
        public CaseHistoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves the full action audit history log for a specific case.
        /// </summary>
        /// <param name="dto">The case identifier and pagination options.</param>
        /// <returns>List of case audit log entries.</returns>
        [HttpGet("GetCaseHistoryByCaseId")]
        public async Task<Result<GetCaseHistoryByCaseIdResponse>> GetCaseHistoryByCaseId([FromQuery] GetCaseHistoryByCaseIdRequest dto)
        {
            return await _mediator.Send(new GetCaseHistoryByCaseIdQuery (dto));
        }

        /// <summary>
        /// Retrieves newspaper/document history log entry by newspaper record id.
        /// </summary>
        /// <param name="dto">The request containing newspaper history identifier.</param>
        /// <returns>Detailed history entry for the newspaper.</returns>
        [HttpGet("GetCaseNewsPaperHistoryById")]
        public async Task<Result<GetCaseNewsPaperHistoryByIdResponse>> GetCaseNewsPaperHistoryById([FromQuery] GetCaseNewsPaperByIdRequest dto)
        {
            return await _mediator.Send(new GetCaseNewsPaperHistoryByIdQuery(dto));
        }
    }
}
