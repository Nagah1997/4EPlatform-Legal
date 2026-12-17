namespace _4EPlatform.Application.Features.CaseFeatures.Command.UpdateCaseDetails
{
    public class CaseAttatchmentRequestValidator : AbstractValidator<UpdateCaseStageRequest>
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        private readonly string[] _allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".docx", ".xlsx", ".txt"
        };

        // Maximum file size: 20 MB
        private const long MaxFileSize = 20 * 1024 * 1024;

        public CaseAttatchmentRequestValidator(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;


            RuleFor(x => x.Attachment)
                .NotNull()
                .WithMessage(x => _localizer["AttachmentFileIsRequired"])
                .Must(BeAValidFile)
                .WithMessage(x => _localizer["AttachmentFileIsRequired"])
                .Must(HaveAllowedExtension)
                .WithMessage(x => _localizer["FileTypeIsNotAllowed"])
                .Must(BeWithinSizeLimit)
                .WithMessage(x => _localizer["FileSizeIsTooLarge"]);

        }

        private bool BeAValidFile(IFormFile? file)
        {
            return file != null && file.Length > 0;
        }

        private bool HaveAllowedExtension(IFormFile? file)
        {
            if (file == null)
                return false;

            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            return !string.IsNullOrEmpty(extension) && _allowedExtensions.Contains(extension);
        }

        private bool BeWithinSizeLimit(IFormFile? file)
        {
            return file != null && file.Length <= MaxFileSize;
        }
    }
}
