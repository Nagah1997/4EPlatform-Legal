using _4EPlatform.Application.Features.Litigants.CreateLitigant.Command;
using _4EPlatform.Domain.Models.CaseModels;
using System.Text.RegularExpressions;

namespace _4EPlatform.Application.Validators.Litigants.CreateLitigant
{
    public class CreateLitigantValidator : AbstractValidator<CreateLitigantCommand>
    {
        private IUnitOfWork _unitOfWork;

        public CreateLitigantValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Request.Name)
                .NotEmpty().WithMessage(_sharedLocalizer["NameIsRequired"])
                .MaximumLength(200).WithMessage(_sharedLocalizer["NameCannotExceed200Characters"]);

            RuleFor(x => x.Request.PhoneNumber)
                .Must(IsValidPhoneNumber)
                .WithMessage(_sharedLocalizer["PhoneHaveOnlyNumber"])
                 .MaximumLength(20).WithMessage(_sharedLocalizer["PhoneNumberCannotExceed20Digits"]);

            RuleFor(x => x.Request.IdentityNumber)
                .Must(IsValidIdentityNumber)
                .WithMessage(_sharedLocalizer["IdentityHaveOnlyNumber"])
                 .MaximumLength(50).WithMessage(_sharedLocalizer["IdentityNumberCannotExceed50Characters"]);
           

            RuleFor(x => x)
                .Must(NameNotExists)
                .WithMessage(_sharedLocalizer["DuplicateName"]);

            RuleFor(x => x)
                .Must(PhoneNotExists)
                .WithMessage(_sharedLocalizer["DuplicatePhone"]);

            RuleFor(x => x)
                .Must(IdentityNotExists)
                .WithMessage(_sharedLocalizer["DuplicateIdentity"]);
        }

        public bool NameNotExists(CreateLitigantCommand command)
        {
            var entity = _unitOfWork.Repository<Litigant>().GetAllAsTracking(x =>
                x.Name == command.Request.Name &&
                x.State != State.Deleted && (command.Request.Id == null || x.Id != command.Request.Id)).FirstOrDefault();

            return entity == null;
        }

        public bool PhoneNotExists(CreateLitigantCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Request.PhoneNumber))
                return true;

            var entity = _unitOfWork.Repository<Litigant>().GetAllAsTracking(x =>
                x.PhoneNumber == command.Request.PhoneNumber &&
                x.State != State.Deleted && (command.Request.Id == null || x.Id != command.Request.Id)).FirstOrDefault();

            return entity == null;
        }

        public bool IdentityNotExists(CreateLitigantCommand command)
        {
            if (string.IsNullOrWhiteSpace(command.Request.IdentityNumber))
                return true;

            var entity = _unitOfWork.Repository<Litigant>().GetAllAsTracking(x =>
                x.IdentityNumber == command.Request.IdentityNumber &&
                x.State != State.Deleted && (command.Request.Id == null || x.Id != command.Request.Id)).FirstOrDefault();

            return entity == null;
        }
        public bool IsValidPhoneNumber(string? phone)
        {
            if (string.IsNullOrEmpty(phone))
                return true;

            return Regex.IsMatch(phone, "^\\d*$");
        }
        public bool IsValidIdentityNumber(string? Identity)
        {
            if (string.IsNullOrEmpty(Identity))
                return true;
            return Regex.IsMatch(Identity, "^\\d*$");

        }
    }
}
