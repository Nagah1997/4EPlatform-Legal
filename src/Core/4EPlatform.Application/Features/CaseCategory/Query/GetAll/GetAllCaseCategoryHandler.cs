


using _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById.Dtos;
using _4EPlatform.Application.IClientGrpc.Category;
using _4EPlatForm.Infrastrucure.Pagination;
using _4EPlatform_studies_Aggregator.Protos.StudyCategories;
using Google.Protobuf.Collections;

namespace _4EPlatform.Application.Features.CaseCategory.Query.GetAll
{
    public class GetAllCaseCategoryHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer , IStudyCategoryClient _CategoriesCalient, StudyCategoryProtoSevice.StudyCategoryProtoSeviceClient _studyCategoryProto)
        : IRequestHandler<GetAllCaseCategoryQuery, Result<GetAllCaseCategoryResponse>>
    {
        /// <summary>
        /// Handles retrieving all Case Categories for a specific case with pagination.
        /// Fetches CaseCategory records based on CaseId,
        /// then retrieves detailed Category data from the external Category service,
        /// maps the data into response DTOs,
        /// and returns the paginated result including total items and pages.
        /// </summary>
        public async Task<Result<GetAllCaseCategoryResponse>> Handle(GetAllCaseCategoryQuery request, CancellationToken cancellationToken)
        {
            var paggination = new ResponsePagination();

            var categories = await _unitOfWork.Repository<Domain.Models.CaseModels.CaseCategory>()
                       .GetAllAsTracking(s => s.CaseId == request.Request.Id , request.Request.PageNumber , request.Request.PageSize , ref paggination)
                       .ToListAsync();


            #region StudyCategoriesData
            var requestCategory = new RequestGetStudyCategoriesByIdsProto();
            var categoryIds = categories.Select(c => c.CategoryId.ToString()).ToList();
            requestCategory.Ids.AddRange(categoryIds);
            var category = _studyCategoryProto.GetCategoriesById(requestCategory);
            #endregion


            var response = new GetAllCaseCategoryResponse();
            if (categories.Any())
            {
                var CaseCategories = (categoryIds ?? new List<string>())
                      .Select(id => FindFullCategoryTree(category?.StudyCategories ?? new RepeatedField<StudyCategoriesDataProto>(), id))
                      .Where(tree => tree != null)
                      .GroupBy(tree => tree!.Id)
                      .Select(g => g.First()!)
                      .ToList();

                response.CaseCategoryDtos = CaseCategories;
            }

            response.TotalItems = paggination.TotalItems;
            response.TotalPages = paggination.TotalPages;
            response.PageSize = paggination.PageSize;
            response.PageIndex = paggination.PageIndex;

            return Result<GetAllCaseCategoryResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }

        #region ReturnStudyCategoriesTree
        private bool FindPath(StudyCategoriesDataProto node, string targetId, List<StudyCategoriesDataProto> path)
        {
            if (node == null) return false;

            path.Add(node);

            if (node.Id != null && node.Id.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                return true;

            foreach (var child in node.StudyCategory)
            {
                if (FindPath(child, targetId, path))
                    return true;
            }

            path.RemoveAt(path.Count - 1);
            return false;
        }

        private GetAllCaseCategoryDto BuildTreeFromPath(List<StudyCategoriesDataProto> path)
        {
            GetAllCaseCategoryDto? root = null;
            GetAllCaseCategoryDto? current = null;

            foreach (var level in path)
            {
                var dto = new GetAllCaseCategoryDto
                {
                    Id = Guid.TryParse(level.Id, out Guid id) ? id : null,
                    NameAr = level.NameAr,
                    NameEn = level.NameEn,
                    ClassificationsType = level.ClassificationsTypes.Select(ct => (ClassificationsType)ct).Distinct().ToList(),
                    StudyCategories = new List<GetAllCaseCategoryDto>()
                };

                if (root == null) root = dto;
                else current!.StudyCategories.Add(dto);

                current = dto;
            }

            return root!;
        }
        private GetAllCaseCategoryDto? FindFullCategoryTree(IEnumerable<StudyCategoriesDataProto> roots, string targetId)
        {
            foreach (var root in roots)
            {
                var path = new List<StudyCategoriesDataProto>();
                if (FindPath(root, targetId, path))
                    return BuildTreeFromPath(path);
            }
            return null;
        }

        #endregion

    }
}
