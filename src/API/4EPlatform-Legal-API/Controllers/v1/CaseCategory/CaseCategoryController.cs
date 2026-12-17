using _4EPlatform.Application.Features.CaseCategory.Command.Delete;
using _4EPlatform.Application.Features.CaseCategory.Command.Insert;
using _4EPlatform.Application.Features.CaseCategory.Query.GetAll;

namespace _4EPlatform_Legal_API.Controllers.v1.CaseCategory
{
  
    /// <summary>
    /// API Controller for managing legal case category mappings.
    /// </summary>
    public class CaseCategoryController(IMediator _mediator) : BaseController
    {
        /// <summary>
        /// Adds or updates categories for a specific case.
        /// 
        /// This endpoint:
        /// - Links new categories to the case.
        /// - Removes unselected categories using soft delete.
        /// - Keeps existing valid categories unchanged.
        /// </summary>
        [HttpPost]
        public async Task<Result<InsertCaseCategoryRespnse>> Insert(
                [FromBody] InsertCaseCategoryRequest request)
                => await _mediator.Send(new InsertCaseCategoryCommand(request));


        /// <summary>
        /// Deletes selected categories for a case by marking them as deleted.
        /// </summary>
        [HttpDelete]
        public async Task<Result<DeleteCaseCategoryResponse>> Delete(
                [FromBody] DeleteCaseCategoryRequest request)
                => await _mediator.Send(new DeleteCaseCategoryCommand(request));


        /// <summary>
        /// Retrieves paginated categories for a case with additional data from external service.
        /// </summary>
        [HttpGet("{Id}")]
        public async Task<Result<GetAllCaseCategoryResponse>> Get(Guid Id,
                [FromQuery] GetAllCaseCategoryRequest request)
        {
            request.Id = Id;
            return await _mediator.Send(new GetAllCaseCategoryQuery(request));
        }
    }
}
