using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.Validation
{
    public class EditessionReportValidator : AbstractValidator<EditSessionReportCommand>
    {
        private IUnitOfWork _unitOfWork;

        public EditessionReportValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        {
            _unitOfWork = unitOfWork;


            //RuleFor(x => x)
            //    .Must(IdentityNotExists)
            //    .WithMessage(_sharedLocalizer["DuplicateIdentity"]);

            //RuleFor(x => x)
            //   .Must(SessionReportAlreadyExist)
            //   .WithMessage(_sharedLocalizer["ThereIsSessionReportAlready"]);

            RuleFor(x => x)
                .Must(CheckDelayRequset)
                .WithMessage(_sharedLocalizer["DelayRequestIsRequiredWhenSessionResultIsDelay"]);

            RuleFor(x => x)
                .Must(CheckDeletionRequset)
                .WithMessage(_sharedLocalizer["DeletionRequestIsRequiredWhenSessionResultIsDeletion"]);

            RuleFor(x => x)
                .Must(CheckJudgmentRequset)
                .WithMessage(_sharedLocalizer["JudgmentRequestIsRequiredWhenSessionResultIsJudgment"]);
            RuleFor(x => x)
                .Must(CheckResultRequest)
                .WithMessage(_sharedLocalizer["OnlyOneOfDelayDeletionOrJudgmentRequestShouldBeProvidedBasedOnSessionResult"]);
        }

        //public bool IdentityNotExists(AddSessionReportCommand command)
        //{
        //    var entity = _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>().GetAllAsTracking(x =>
        //        x.Id == command.Request.CaseStageSessionId &&
        //        x.State != State.Deleted ).FirstOrDefault();

        //    return entity == null;
        //}

        //public bool SessionReportAlreadyExist(EditSessionReportCommand command)
        //{
        //    var entity = _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.SessionReport>().GetAllAsTracking(x =>
        //        x.CaseStageSessionId == command.Request.CaseStageSessionId &&
        //        x.State != State.Deleted).FirstOrDefault();

        //    if (entity != null)
        //    {
        //        return false;
        //    }
        //    return entity == null;
        //}

        public bool CheckDelayRequset(EditSessionReportCommand command)
        {
            if (command.Request.SessionResult == SessionResult.Delay)
            {
                var delayRequest = command.Request.delayRequest;
                if (delayRequest == null)
                {
                    return false;
                }

            }
            return true;
        }

        public bool CheckDeletionRequset(EditSessionReportCommand command)
        {

            if (command.Request.SessionResult == SessionResult.Deletion)
            {
                var deletionRequest = command.Request.deletionRequest;
                if (deletionRequest == null)
                {
                    return false;
                }
            }
            return true;
        }

        public bool CheckJudgmentRequset(EditSessionReportCommand command)
        {

            if (command.Request.SessionResult == SessionResult.Judgment)
            {
                var judgmentRequest = command.Request.judgmentRequest;
                if (judgmentRequest == null)
                {
                    return false;
                }
            }
            return true;


        }
        public bool CheckResultRequest(EditSessionReportCommand command)
        {
            if (command.Request.SessionResult == SessionResult.Delay)
            {
                if (command.Request.deletionRequest != null || command.Request.judgmentRequest != null)
                {
                    return false;
                }
            }
            else if (command.Request.SessionResult == SessionResult.Deletion)
            {
                if (command.Request.delayRequest != null || command.Request.judgmentRequest != null)
                {
                    return false;
                }
            }
            else if (command.Request.SessionResult == SessionResult.Judgment)
            {
                if (command.Request.delayRequest != null || command.Request.deletionRequest != null)
                {
                    return false;
                }
            }
            return true;
        }


    }
}
