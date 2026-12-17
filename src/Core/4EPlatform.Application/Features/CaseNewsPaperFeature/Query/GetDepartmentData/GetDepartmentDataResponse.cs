namespace _4EPlatform.Application.Features.CaseNewsPaperFeature.Query.GetDepartmentData
{
    public class GetDepartmentDataResponse
    {
        public List<DepartmentDataResponse> Departments { get; set; } = [];
    }

    public class DepartmentDataResponse
    {
        public Guid Id { get; set; }
        public Guid IdentityId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsExpandable { get; set; }
        public bool IsDefaultFoldable { get; set; }
        public Guid? TemplateId { get; set; }
        public int? FieldsLocation { get; set; }
        public List<FieldDataResponse> Fields { get; set; } = [];

    }

    public class FieldDataResponse
    {
        public Guid Id { get; set; }
        public Guid IdentityId { get; set; }
        public Guid? TemplateDepartmentId { get; set; }

        public int FieldsType { get; set; }
        public string? Name { get; set; }
        public string? Placeholder { get; set; }
        public bool IsRequired { get; set; }

        public int? TextType { get; set; }
        public int? MinLength { get; set; }
        public int? MaxLength { get; set; }
        public string? MessageError { get; set; }

        public int? DateTimeType { get; set; }
        public int? DocumentType { get; set; }

        public int? FileSize { get; set; }
        public int? MaxHeight { get; set; }
        public int? MaxWidth { get; set; }

        public int? ImageType { get; set; }

        public string FieldName { get; set; }

        public string FieldValue { get; set; }
        public List<OptionDataResponse> Options { get; set; } = [];

    }

    public class OptionDataResponse
    {
        public Guid Id { get; set; }
        public Guid TemplateDepartmentFieldId { get; set; }
        public string? Value { get; set; }
        public int OptionType { get; set; }

        public string OptionName { get; set; }
        public bool OptionValue { get; set; }

    }
}