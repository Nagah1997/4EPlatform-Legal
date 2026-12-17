using _4EPlatform.Application.Features.CaseFeatures.Query.Dto;

namespace _4EPlatform.Application.Mapping.CaseMapping
{
    public interface ICaseMappingDto
    {
        Task MapExternalData(params CaseDetailsDto[] caseDetailsDtos);
    }
}