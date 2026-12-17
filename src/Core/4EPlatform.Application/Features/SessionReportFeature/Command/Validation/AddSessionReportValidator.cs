using _4EPlatform.Application.Features.Litigants.CreateLitigant.Command;
using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.Validation
{


    public class AddSessionReportValidator : AbstractValidator<AddSessionReportCommand>
    {
        private IUnitOfWork _unitOfWork;

        public AddSessionReportValidator(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        {
            _unitOfWork = unitOfWork;


            //RuleFor(x => x)
            //    .Must(IdentityNotExists)
            //    .WithMessage(_sharedLocalizer["DuplicateIdentity"]);

            RuleFor(x => x)
               .Must(SessionReportAlreadyExist)
               .WithMessage(_sharedLocalizer["ThereIsSessionReportAlready"]);
          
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

            RuleFor(x => x)
                .Must(DelaySessionDateNotBeforeFirstSession)
                .WithMessage(_sharedLocalizer["DelaySessionDateCannotBeBeforeFirstSessionDate"]);

            RuleFor(x => x)
                .Must(DelayExchangeMemoDateNotBeforeFirstSession)
                .WithMessage(_sharedLocalizer["DelayExchangeMemoDateCannotBeBeforeFirstSessionDate"]);
        }

        //public bool IdentityNotExists(AddSessionReportCommand command)
        //{
        //    var entity = _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>().GetAllAsTracking(x =>
        //        x.Id == command.Request.CaseStageSessionId &&
        //        x.State != State.Deleted ).FirstOrDefault();

        //    return entity == null;
        //}

        public bool SessionReportAlreadyExist(AddSessionReportCommand command)
        {
            var entity = _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.SessionReport>().GetAllAsTracking(x =>
                x.CaseStageSessionId == command.Request.CaseStageSessionId &&
                x.State != State.Deleted).FirstOrDefault();

            if (entity != null)
            {
                return false;
            }
            return entity == null;
        }

        public bool CheckDelayRequset(AddSessionReportCommand command)
        {
            if(command.Request.SessionResult== SessionResult.Delay)
            {
                var delayRequest = command.Request.delayRequest; 
                if (delayRequest == null)
                {
                    return false;
                }

            }
             return true;
        }

        public bool CheckDeletionRequset(AddSessionReportCommand command)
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

        public bool CheckJudgmentRequset(AddSessionReportCommand command)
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

        public bool CheckResultRequest(AddSessionReportCommand command)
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

        private bool DelaySessionDateNotBeforeFirstSession(AddSessionReportCommand command)
        {
            if (command.Request.SessionResult != SessionResult.Delay)
                return true;

            var sessionDate = command.Request.delayRequest?.SessionDate;
            if (!sessionDate.HasValue)
                return true;

            var firstSessionDate = GetFirstSessionDate(command.Request.CaseStageSessionId);
            if (!firstSessionDate.HasValue)
                return true;

            return sessionDate.Value.Date >= firstSessionDate.Value.Date;
        }

        private bool DelayExchangeMemoDateNotBeforeFirstSession(AddSessionReportCommand command)
        {
            if (command.Request.SessionResult != SessionResult.Delay)
                return true;

            var exchangeDate = command.Request.delayRequest?.DateExchangeMemo;
            if (!exchangeDate.HasValue)
                return true;

            var firstSessionDate = GetFirstSessionDate(command.Request.CaseStageSessionId);
            if (!firstSessionDate.HasValue)
                return true;

            return exchangeDate.Value.Date >= firstSessionDate.Value.Date;
        }

        private DateTime? GetFirstSessionDate(Guid caseStageSessionId)
        {
            var caseStageId = _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(x => x.Id == caseStageSessionId && x.State != State.Deleted)
                .Select(x => x.CaseStageId)
                .FirstOrDefault();

            if (caseStageId == Guid.Empty)
                return null;

            return _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(x => x.CaseStageId == caseStageId && x.State != State.Deleted)
                .OrderBy(x => x.SessionDate)
                .Select(x => (DateTime?)x.SessionDate)
                .FirstOrDefault();
        }
    }
}
