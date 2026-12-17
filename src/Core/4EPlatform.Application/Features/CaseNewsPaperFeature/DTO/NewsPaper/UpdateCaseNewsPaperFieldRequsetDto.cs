namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper
{

    public class UpdateCaseNewsPaperFieldRequestDto
    {
        public Guid? Id { get; set; }
        public bool IsDeleted { get; set; }

        public string FieldName { get; set; }
        public string? FieldValue { get; set; }
        public Guid FiledIdentity { get; set; }
        //public IFormFile? FormFile { get; set; }
        public List<IFormFile>? FormFiles { get; set; } = new List<IFormFile>();

        public FieldsType FieldsType { get; set; }

        public List<UpdateCaseNewsPaperFieldOptionRequestDto> ? newsPaperFieldOptins { get; set; } = new List<UpdateCaseNewsPaperFieldOptionRequestDto>();
    }

    public class UpdateCaseNewsPaperFieldOptionRequestDto
    {
        public Guid? Id { get; set; }
        public bool IsDeleted { get; set; }
        public string OptionName { get; set; }
        public bool OptionValue { get; set; }

    }
}
