using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UploadHelper.Helpers;
using CaseNewsPaperFieldOptin = _4EPlatform.Domain.Models.CaseNewsPaperModels.CaseNewsPaperFieldOptin;

namespace _4EPlatform.Application.Helpers
{
    public static class UpdateCaseNewsPaperDepartment
    {
        public static async Task UpdateDepartment(
            CaseNewsPaper caseNewsPaper,
            IWebHostEnvironment hostingEnvironment,
            params UpdateCaseNewsPaperDepartmentRequestDto[] requestDtos)
        {
            if (requestDtos is null || requestDtos.Length == 0)
                return;

            foreach (var departmentDto in requestDtos)
            {
                if (departmentDto.Id is null)
                {
                    await AddDepartment(caseNewsPaper, hostingEnvironment, departmentDto);
                }
                else
                {
                    var existingDepartment = caseNewsPaper.CaseNewsPaperDepartments
                        .FirstOrDefault(d => d.Id == departmentDto.Id);

                    if (existingDepartment is null)
                        throw new InvalidOperationException($"Department with Id {departmentDto.Id} does not exist.");

                    await UpdateExistingDepartment(existingDepartment, departmentDto, hostingEnvironment);
                }
            }
        }

        private static async Task AddDepartment(
            CaseNewsPaper caseNewsPaper,
            IWebHostEnvironment hostingEnvironment,
            UpdateCaseNewsPaperDepartmentRequestDto departmentDto)
        {
            var department = new CaseNewsPaperDepartment
            {
                Name = departmentDto.DepartmentName,
                DepartmentIdentity = departmentDto.DepartmentIdentity
            };

            if (departmentDto.CaseNewsPaperFields is not null)
            {
                foreach (var fieldDto in departmentDto.CaseNewsPaperFields)
                {
                    var field = await CreateFieldAsync(fieldDto, hostingEnvironment);
                    department.CaseNewsPaperFields.Add(field);
                }
            }

            caseNewsPaper.CaseNewsPaperDepartments.Add(department);
        }

        private static async Task UpdateExistingDepartment(
            CaseNewsPaperDepartment existingDepartment,
            UpdateCaseNewsPaperDepartmentRequestDto departmentDto,
            IWebHostEnvironment hostingEnvironment)
        {
            if (departmentDto.IsDeleted)
            {
                existingDepartment.State = State.Deleted;
                foreach (var caseNewsPaperField in existingDepartment.CaseNewsPaperFields)
                {
                    caseNewsPaperField.State = State.Deleted;

                    foreach (var caseNewsPaperFieldOptin in caseNewsPaperField.CaseNewsPaperFieldOptins)
                    {
                        caseNewsPaperFieldOptin.State = State.Deleted;
                    }
                }
                return;
            }

            existingDepartment.Name = departmentDto.DepartmentName;
            existingDepartment.DepartmentIdentity = departmentDto.DepartmentIdentity;

            if (departmentDto.CaseNewsPaperFields is null)
                return;

            foreach (var fieldDto in departmentDto.CaseNewsPaperFields)
            {
                if (fieldDto.Id is null)
                {
                    // New field
                    var newField = await CreateFieldAsync(fieldDto, hostingEnvironment);
                    existingDepartment.CaseNewsPaperFields.Add(newField);
                }
                else
                {
                    var existingField = existingDepartment.CaseNewsPaperFields
                        .FirstOrDefault(f => f.Id == fieldDto.Id);

                    if (existingField is null)
                        throw new InvalidOperationException($"CaseNewsPaperField with Id {fieldDto.Id} does not exist.");

                    await UpdateExistingField(existingField, fieldDto, hostingEnvironment);
                }
            }
        }

        private static async Task UpdateExistingField(
            CaseNewsPaperField existingField,
            UpdateCaseNewsPaperFieldRequestDto fieldDto,
            IWebHostEnvironment hostingEnvironment)
        {
            if (fieldDto.IsDeleted)
            {
                existingField.State = State.Deleted;
                foreach (var caseNewsPaperFieldOptin in existingField.CaseNewsPaperFieldOptins)
                {
                    caseNewsPaperFieldOptin.State = State.Deleted;
                }
                return;
            }

            string? formFilePath = null;

            if (fieldDto.FormFiles != null && fieldDto.FormFiles.Count() > 0)
            {
                foreach (var formFile in fieldDto.FormFiles)
                {
                    var path = await Upload.UploadFileSmartAsync(formFile, hostingEnvironment, $"CaseNewsPaperField/{Guid.NewGuid()}FieldAttachments");
                    formFilePath = string.IsNullOrEmpty(formFilePath) ? path : $"{formFilePath},{path}";
                }
            }
            existingField.FieldName = fieldDto.FieldName;
            existingField.FieldsType = fieldDto.FieldsType;
            existingField.FiledIdentity = fieldDto.FiledIdentity;
            existingField.FieldValue = formFilePath ?? fieldDto.FieldValue;

            if (fieldDto.newsPaperFieldOptins is null)
                return;

            foreach (var optionDto in fieldDto.newsPaperFieldOptins)
            {
                if (optionDto.Id is null)
                {
                    // New option
                    existingField.CaseNewsPaperFieldOptins.Add(new CaseNewsPaperFieldOptin
                    {
                        OptionName = optionDto.OptionName,
                        OptionValue = optionDto.OptionValue
                    });
                }
                else
                {
                    var existingOption = existingField.CaseNewsPaperFieldOptins
                        .FirstOrDefault(o => o.Id == optionDto.Id);

                    if (existingOption is null)
                        throw new InvalidOperationException($"CaseNewsPaperFieldOption with Id {optionDto.Id} does not exist.");

                    UpdateExistingOption(existingOption, optionDto);
                }
            }
        }

        private static void UpdateExistingOption(
            CaseNewsPaperFieldOptin existingOption,
            UpdateCaseNewsPaperFieldOptionRequestDto optionDto)
        {
            if (optionDto.IsDeleted)
            {
                existingOption.State = State.Deleted;
                return;
            }

            existingOption.OptionName = optionDto.OptionName;
            existingOption.OptionValue = optionDto.OptionValue;
        }

        private static async Task<CaseNewsPaperField> CreateFieldAsync(
            UpdateCaseNewsPaperFieldRequestDto fieldDto,
            IWebHostEnvironment hostingEnvironment)
        {
            string? formFilePath = null;
            if (fieldDto.FormFiles != null && fieldDto.FormFiles.Count() > 0)
            {
                foreach (var formFile in fieldDto.FormFiles)
                {
                    var path = await Upload.UploadFileSmartAsync(formFile, hostingEnvironment, $"CaseNewsPaperField/{Guid.NewGuid()}FieldAttachments");
                    formFilePath = string.IsNullOrEmpty(formFilePath) ? path : $"{formFilePath},{path}";
                }
            }

            var field = new CaseNewsPaperField
            {
                FieldName = fieldDto.FieldName,
                FieldValue = formFilePath ?? fieldDto.FieldValue,
                FiledIdentity = fieldDto.FiledIdentity,
                FieldsType = fieldDto.FieldsType
            };

            if (fieldDto.newsPaperFieldOptins is not null)
            {
                foreach (var optionDto in fieldDto.newsPaperFieldOptins)
                {
                    field.CaseNewsPaperFieldOptins.Add(new CaseNewsPaperFieldOptin
                    {
                        OptionName = optionDto.OptionName,
                        OptionValue = optionDto.OptionValue
                    });
                }
            }

            return field;
        }
    }

}

