using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Helpers
{
    public static class AddCaseNewsPaperDepartmentHelper
    {
        public static async Task Add(CaseNewsPaper caseNewsPaper, List<CaseNewsPaperDepartmentRequsetDto>? CaseNewsPaperDepartments, IWebHostEnvironment _hosting)
        {
            if (CaseNewsPaperDepartments != null && CaseNewsPaperDepartments.Any())
            {
                foreach (var item in CaseNewsPaperDepartments)
                {

                    var caseNewsPaperDepartment = new CaseNewsPaperDepartment()
                    {
                        Name = item.DepartmentName,
                        DepartmentIdentity = item.DepartmentIdentity,
                    };
                    foreach (var CaseNewsPaperField in item.CaseNewsPaperFields)
                    {
                        string? FormFilePath = null;

                        if (CaseNewsPaperField.FormFile != null && CaseNewsPaperField.FormFile.Count() > 0)
                        {
                            foreach (var formFile in CaseNewsPaperField.FormFile)
                            {
                                var path = await Upload.UploadFileSmartAsync(formFile, _hosting, $"CaseNewsPaperField/{Guid.NewGuid()}FieldAttachments");
                                FormFilePath = string.IsNullOrEmpty(FormFilePath) ? path : $"{FormFilePath},{path}";
                            }
                        }
                        var addcaseNewsPaperField = new CaseNewsPaperField()
                        {
                            FieldName = CaseNewsPaperField.FieldName,
                            FieldValue = FormFilePath ?? CaseNewsPaperField.FieldValue,

                            FiledIdentity = CaseNewsPaperField.FiledIdentity,
                            FieldsType = CaseNewsPaperField.FieldsType,
                        };


                        foreach (var option in CaseNewsPaperField.CaseNewsPaperFieldOptins)
                        {
                            var addOption = new Domain.Models.CaseNewsPaperModels.CaseNewsPaperFieldOptin
                            {
                                OptionName = option.OptionName,
                                OptionValue = option.OptionValue,
                            };

                            addcaseNewsPaperField.CaseNewsPaperFieldOptins.Add(addOption);
                        }
                        caseNewsPaperDepartment.CaseNewsPaperFields.Add(addcaseNewsPaperField);

                    }
                    caseNewsPaper.CaseNewsPaperDepartments.Add(caseNewsPaperDepartment);
                }

            }
        }


    }
}
