namespace _4EPlatform.Application.Features.NewsPaper.Query.GetRivalNewsPapers
{
    public class GetRivalNewsPapersResponse
    {
        public List<GetRivalNewsPapersDTO> Data { get; set; } = new List<GetRivalNewsPapersDTO>();
        public ResponsePagination ResponsePagination { get; set; } = new ResponsePagination();
    }
    public class GetRivalNewsPapersDTO
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public CaseNewsPaperType CaseNewsPaperType { get; set; }
        public SourceType SourceType { get; set; }
        public string PleadingStageNameAr { get; set; }
        public string PleadingStageNameEn { get; set; }
    }

}
