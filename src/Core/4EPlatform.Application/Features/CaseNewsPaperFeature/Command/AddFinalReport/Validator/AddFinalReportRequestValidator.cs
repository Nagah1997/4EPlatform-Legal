using _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.AddFinalReport
{
    public class AddFinalReportRequestValidator : AbstractValidator<AddFinalReportRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public AddFinalReportRequestValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;
            RuleFor(x => x.TemplateId)
                .NotEmpty()
                .WithMessage(_stringLocalizer["TemplateIdRequired"]);

            RuleFor(x => x.CaseId)
                .NotEmpty()
                .WithMessage(_stringLocalizer["CaseIdRequired"]);

            RuleFor(x => x).CustomAsync(async (request, context, cancellationToken) =>
            {
                var caseEntity = await _unitOfWork.Repository<Case>()
                    .GetAllAsTracking(x => x.Id == request.CaseId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (caseEntity is null)
                {
                    context.AddFailure(_stringLocalizer["CaseNotFound"]);
                    return;
                }

                if (caseEntity.CaseTeamMembers.FirstOrDefault(x =>
                        x.TeamMemberType == TeamMemberType.LegalSecretary &&
                        x.State != State.Deleted)?.CaseMemberProgress != CaseMemberProgress.InProgress)
                {
                    context.AddFailure(_stringLocalizer["SecretaryTechnicalOfficeIsNotInProgress"]);
                }

                if (caseEntity.CaseStatus != CaseStatus.AwaitingFinalReport)
                {
                    context.AddFailure(_stringLocalizer["CaseIsNotAwaitingFinalReport"]);
                }
            });
        }
    }
}
