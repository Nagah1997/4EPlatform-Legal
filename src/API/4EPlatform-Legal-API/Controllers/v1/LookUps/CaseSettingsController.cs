using _4EPlatform.Application.Features.CaseDirection.Query;
using _4EPlatform.Application.Features.LookUps.CourtAreaFeature;
using _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId;
using _4EPlatform.Application.Features.LookUps.Courts.Query;
using _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;
using _4EPlatform_studies_API.Controllers;
using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace _4EPlatform_Legal_API.Controllers.v1.LookUps
{
    /// <summary>
    /// API Controller for retrieving combined case configuration lookup settings (case directions, courts, lawsuit types).
    /// </summary>
    public class CaseSettingsController : BaseController
    {
        private readonly IMediator _mediator;

        public CaseSettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves all case directions that match the specified query parameters.
        /// </summary>
        /// <param name="requestdto">An object containing the filtering and pagination criteria for retrieving case directions. Cannot be null.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a <see
        /// cref="Result{CaseDirectionIdResponse}"/> with the list of matching case directions and related metadata.</returns>
        [HttpGet("GetCaseDirection")]
        public async Task<Result<CaseDirectionIdResponse>> GetAllCaseDirections([FromQuery] GetCaseDirectionRequest requestdto)
        => await _mediator.Send(new GetCaseDirectionIdQuery(requestdto));

        /// <summary>
        /// Retrieves courts linked to a specific case direction identifier.
        /// </summary>
        /// <param name="lkCaseDirectionId">The lookup case direction unique identifier.</param>
        /// <returns>List of courts under the specified case direction.</returns>
        [HttpGet("GetCourtsByLKCaseDirectionId/{lkCaseDirectionId}")]
        public async Task<Result<List<GetCourtByLKCaseDirectionIdResponse>>> GetCourtsByLKCaseDirectionId(Guid lkCaseDirectionId)
        {
            return await _mediator.Send(new GetCourtsByLKCaseDirectionIdQuery(lkCaseDirectionId));
        }

        /// <summary>
        /// Retrieves all lawsuit types lookup records.
        /// </summary>
        /// <param name="requestdto">Filter and pagination criteria.</param>
        /// <returns>List of lawsuit types.</returns>
        [HttpGet("GetAllLawsuitTypes")]
        public async Task<Result<GetAllLawsuitTypeResponse>> GetAllLawsuitTypes([FromQuery] GetAllLawsuitTypesRequest requestdto)
            => await _mediator.Send(new GetAllLawsuitTypesQuery(requestdto));
    }
}