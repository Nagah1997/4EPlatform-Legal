using _4EPlatform.Application.Resources;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Cases.AttachmentCases.Commands.DeleteAttachmentCase;

public class DeleteAttachmentCaseValidator : AbstractValidator<DeleteAttachmentCaseRequest>
{
    private readonly IStringLocalizer<SharedResource> _stringLocalizer;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteAttachmentCaseValidator(
        IStringLocalizer<SharedResource> stringLocalizer,
        IUnitOfWork unitOfWork)
    {
        _stringLocalizer = stringLocalizer;
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage(_stringLocalizer["AttachmentCaseIdIsRequired"]);
    }           
}