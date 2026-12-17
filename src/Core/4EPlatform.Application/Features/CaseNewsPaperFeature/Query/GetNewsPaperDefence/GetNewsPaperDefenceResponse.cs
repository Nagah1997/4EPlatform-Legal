using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.Defence;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Query.GetNewsPaperDefence
{
    public class GetNewsPaperDefenceResponse : ResponsePagination
    {
        public List<NewsPaperDefenceReturnDto> newsPaperDefenceReturnDtos { get; set; }
    }
}
