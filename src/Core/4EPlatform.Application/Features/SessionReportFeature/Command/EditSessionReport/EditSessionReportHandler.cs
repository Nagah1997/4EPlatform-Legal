using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport.HandleSessionResult;
using _4EPlatform.Application.Features.SessionReportFeature.Command.Validation;
using _4EPlatform.Domain;
using _4EPlatform.Domain.Models.CaseModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.SessionModels;
using _4EPlatForm.Infrastrucure.Pagination;
using UploadHelper.Helpers;
using static Azure.Core.HttpHeader;

namespace _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport
{
    /// <summary>
    /// Orchestrates the AddSessionReport flow:
    /// 1. Validates the request.
    /// 2. Creates the SessionReport entity.
    /// 3. Closes the current CaseStageSession.
    /// 4. Delegates business logic to the matching IHandleSessionResult strategy.
    /// 5. Persists attachments, saves, and commits.
    /// </summary>
    /// <summary>
    /// Handler for processing <see cref="EditSessionReportCommand"/> to update session report details and attachments.
    /// </summary>
    public class EditSessionReportHandler : IRequestHandler<EditSessionReportCommand, Result<EditSessionReportResponse>>
    {
        private readonly IUnitOfWork                    _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid                           _loggedInUser;
        private readonly IWebHostEnvironment            _hosting;
        public  ResponsePagination                      _ResponsePagination;

        public EditSessionReportHandler(
            IUnitOfWork                       unitOfWork,
            IStringLocalizer<SharedResource>  sharedLocalizer,
            IHttpContextAccessor              httpContextAccessor,
            IWebHostEnvironment               hosting)
        {
            _unitOfWork         = unitOfWork;
            _sharedLocalizer    = sharedLocalizer;
            _loggedInUser       = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _hosting            = hosting;
            _ResponsePagination = new ResponsePagination();
        }

        public async Task<Result<EditSessionReportResponse>> Handle(
            EditSessionReportCommand command,
            CancellationToken       cancellationToken)
        {
            // ── 1. Validate ───────────────────────────────────────────────────────
            var validator        = new EditessionReportValidator(_unitOfWork, _sharedLocalizer);
            var validationResult = await validator.ValidateAsync(command);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<EditSessionReportResponse>.Error(new ErrorList(errors));
            }

            var oldSessionReport = await _unitOfWork.Repository<SessionReport>()
            .GetAllAsTracking(s => s.Id == command.SessionReportId)
            .Include(sr => sr.CaseStageSession)
                .ThenInclude(s => s.CaseStage)
                    .ThenInclude(cs => cs.Case)
            .Include(sr => sr.CaseStageSession)
                .ThenInclude(s => s.CaseStage)
                    .ThenInclude(cs => cs.CaseStageSessions)
              .Include(sr => sr.SessionReportAttachments)
            .FirstOrDefaultAsync(cancellationToken);

            if (oldSessionReport is null)
                return Result<EditSessionReportResponse>.Error(_sharedLocalizer["SessionReportNotFound"]);

            // ── 2. Load session with full navigation graph ────────────────────────
            var session = oldSessionReport.CaseStageSession;
            if (session is null)
                return Result<EditSessionReportResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);

            var IsJudgementFile =   _unitOfWork.Repository<CaseStageAttachment>()
                .GetAllAsNoTracking(a => a.CaseStageSessionId == session.Id && a.IsJudgementFile)
                .Any();
            if (IsJudgementFile)
                return Result<EditSessionReportResponse>.Error(_sharedLocalizer["CannotEditSessionReportWithJudgmentFile"]);

            var CaseStage = session.CaseStage;

            var SessionAfterOldSessionReport =await  _unitOfWork.Repository<Domain.Models.SessionModels.CaseStageSession>()
                .GetAllAsNoTracking(a => /*a.CaseStageId == CaseStage.Id && a.CreatedOn > session.CreatedOn&&*/
                                    //a.SessionReport.Any()&&
                                    a.OldSessionReportId==oldSessionReport.Id)
                .Include(s => s.SessionReport)
                .FirstOrDefaultAsync(cancellationToken);

            if (SessionAfterOldSessionReport !=null&& SessionAfterOldSessionReport.SessionReport.Any())
                return Result<EditSessionReportResponse>.Error(_sharedLocalizer["CannotEditSessionReportBecauseThereIsASessionAfterIt"]);

            if(oldSessionReport.SessionResult != command.Request.SessionResult)
            {
                return Result<EditSessionReportResponse>.Error(_sharedLocalizer["CannotChangeSessionResult"]);
            }

            // ── 3. Execute inside a transaction ───────────────────────────────────
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                UpdateSessionReportAsync(oldSessionReport, command);

                session.sessionStatus = SessionStatus.Finished;
                CaseStage.IsDeletion = false;
                
                var result = await UpdatedSessionResult(command, session, SessionAfterOldSessionReport, cancellationToken);
               
                if (!result.IsSuccess)
                {
                    return result;
                }

                if (command.Request.Attachment is { Count: > 0 })
                    await AddAttachmentsAsync(command, oldSessionReport);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitAsync();

                return Result<EditSessionReportResponse>.Success(
                   new EditSessionReportResponse
                   {
                       SessionReportDto = new SessionReportResponseDto
                       {
                           Id = oldSessionReport.Id
                       },
                   },
                    _sharedLocalizer["UpdatedSuccessfully"]);
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }

        private async Task<Result<EditSessionReportResponse>> UpdatedSessionResult(
            EditSessionReportCommand command,
            Domain.Models.SessionModels.CaseStageSession session, 
            Domain.Models.SessionModels.CaseStageSession? SessionAfterOldSessionReport, 
            CancellationToken cancellationToken)
        {
            if (command.Request.SessionResult == SessionResult.Delay)
            {

                if (SessionAfterOldSessionReport == null)
                    return Result<EditSessionReportResponse>.Error(_sharedLocalizer["CannotDelaySessionReportBecauseThereIsNoSessionAfterIt"]);
                
                var exchangeDuration = await _unitOfWork
                    .Repository<RegulatoryDuration>()
                    .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ExchangeOfNotes && r.State == State.NotDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (exchangeDuration is null)
                    return Result<EditSessionReportResponse>.Error(_sharedLocalizer["ExchangeDurationNotFound"]);

                session.CaseStage.Case.RegulatoryDurationId = exchangeDuration.Id;
                session.CaseStage.Case.FromRegulatoryDuration = session.CaseStage.Case.FromRegulatoryDuration;
                session.CaseStage.Case.ToRegulatoryDuration = command.Request.delayRequest?.DateExchangeMemo ?? DateTime.Now.AddDays((double)exchangeDuration.NumberOfDays);

                SessionAfterOldSessionReport.SessionDate = command.Request.delayRequest?.SessionDate ?? SessionAfterOldSessionReport.SessionDate;
                SessionAfterOldSessionReport.SessionTime = command.Request.delayRequest?.SessionTime?.TimeOfDay ?? SessionAfterOldSessionReport.SessionTime;
                SessionAfterOldSessionReport.DateExchangeMemo = command.Request.delayRequest?.DateExchangeMemo ?? SessionAfterOldSessionReport.DateExchangeMemo;
            }


            if (command.Request.SessionResult == SessionResult.Deletion)
            {
                var resumptionDuration = await _unitOfWork
                    .Repository<RegulatoryDuration>()
                    .GetAllAsNoTracking(r => r.regulatoryDurationType == RegulatoryDurationType.ResumptionOfTheRoute && r.State == State.NotDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                session.CaseStage.Case.RegulatoryDurationId = resumptionDuration?.Id;
                session.CaseStage.Case.FromRegulatoryDuration = session.CaseStage.Case.FromRegulatoryDuration;
                session.CaseStage.Case.ToRegulatoryDuration = command.Request.deletionRequest?.ReturnCaseDuration
                                               ?? (resumptionDuration is not null
                                                   ? DateTime.Now.AddDays((double)resumptionDuration.NumberOfDays)
                                                   : null);
            }

            return Result<EditSessionReportResponse>.Success(null);
        }



        private void  UpdateSessionReportAsync(SessionReport sessionReport, EditSessionReportCommand command)
        {
            var req = command.Request;
            sessionReport.IsAttended = req.IsAttended ?? sessionReport.IsAttended;
            //sessionReport.SessionResult = req.SessionResult ;
            sessionReport.Notes = req.Notes ?? sessionReport.Notes;

            // Reason is stored here only — not on CaseStageSession
            sessionReport.Reason =  req.deletionRequest?.Reason ?? req.delayRequest?.Reason  ?? sessionReport.Reason;

            // Judgment-specific fields
            sessionReport.SummeryJudgmenType = req.judgmentRequest?.SummeryJudgmenType?? sessionReport.SummeryJudgmenType;
            sessionReport.JudgmentComment = req.judgmentRequest?.JudgmentComment ?? sessionReport.JudgmentComment;
          
            // Deletion-specific field
            sessionReport.ReturnCaseDuration = req.deletionRequest?.ReturnCaseDuration ?? sessionReport.ReturnCaseDuration;
        }

        private async Task AddAttachmentsAsync(EditSessionReportCommand command, SessionReport sessionReport)
        {

            if(command.Request.Attachment is not null) 
            {
            
               await _unitOfWork.Repository<SessionReportAttachment>()
                    .RemoveRange(sessionReport.SessionReportAttachments);            
            }

            foreach (var dto in command.Request.Attachment ?? new())
            {
                var fileUrl = dto.AttachmentFile is not null
                    ? await Upload.UploadFileSmartAsync(
                          dto.AttachmentFile,
                          _hosting,
                          $"SessionReport/{Guid.NewGuid()}SessionReportAttachments")
                    : dto.FileUrl;

                sessionReport.SessionReportAttachments.Add(new SessionReportAttachment
                {
                    FileName           = Upload.GetFileName(dto.FileName),
                    Name               = dto.Name,
                    FileUrl            = fileUrl,
                    Description        = dto.Description,
                    Note               = dto.Note,
                    LkAttachmentTypeId = dto.LkAttachmentTypeId,
                    LkSecretLevelId    = dto.LkSecretLevelId,
                });
            }
        }


     
        }
}
