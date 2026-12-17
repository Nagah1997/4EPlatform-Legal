using _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos;
using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;

namespace _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare
{
    public class GetCaseStagesForShareResponse
    {
        public List<SharedCaseStageDto> PleadingStages { get; set; } = new();
        public List<SharedCaseStageDto> ExecutionStages { get; set; } = new();
        public List<GetNewsPaperDtoResponse> FinalReports { get; set; } = new();
    }
}