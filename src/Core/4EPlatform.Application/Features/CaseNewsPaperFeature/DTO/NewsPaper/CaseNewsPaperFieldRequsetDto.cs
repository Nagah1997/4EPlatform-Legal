namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper
{
    public class CaseNewsPaperFieldRequsetDto
    {
        public string? FieldName { get; set; }
        public string? FieldValue { get; set; }
        public Guid FiledIdentity { get; set; }
        public FieldsType FieldsType { get; set; }

        public List<IFormFile>? FormFile { get; set; }

        public List<CaseNewsPaperFieldOptin> CaseNewsPaperFieldOptins { get; set; } = new List<CaseNewsPaperFieldOptin>();
    }
}

