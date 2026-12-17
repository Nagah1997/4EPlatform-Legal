using _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.SessionModels;
using UploadHelper.Helpers;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseStageFeaure.Command.AddJudgementFile
{
    public class AddJudgementFileHandler : IRequestHandler<AddJudgementFileCommand, Result<AddJudgementFileResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IWebHostEnvironment _hosting;
        public AddJudgementFileHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor _httpContextAccessor,
            IWebHostEnvironment hosting,
            INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _hosting = hosting;
        }

        /// <summary>
        /// Adds a new judgment file to a case stage, uploading the document and persisting the metadata after validating user authorization.
        /// </summary>
        public async Task<Result<AddJudgementFileResponse>> Handle(AddJudgementFileCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Adds a new judgement file to a specific case stage or case stage session.
            /// The file can be uploaded directly or referenced using an existing file URL.
            /// The judgement file will be stored as an attachment associated with the case stage.
            /// </summary>
            /// <param name="request">
            /// The command containing the judgement file information including
            /// file metadata, optional uploaded file, and related case stage identifiers.
            /// </param>
            /// <param name="cancellationToken">
            /// A token used to cancel the operation if requested.
            /// </param>
            /// <returns>
            /// A result containing the identifier of the newly created judgement file attachment.
            /// </returns>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user does not have permission to add a judgement file.
            /// </exception>
            /// <exception cref="ValidationException">
            /// Thrown if the provided attachment data is invalid or incomplete.
            /// </exception>

            var attachmentDto = request.Request.Attachment;

            var CaseStageSession = await _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>()
               .GetAllAsTracking(x => x.Id == attachmentDto.CaseStageSessionId)
               .Include(c => c.SessionReport)
               .Include(c => c.CaseStage)
                   .ThenInclude(cs => cs.Case)
                       .ThenInclude(c => c.CaseTeamMembers)
               .Include(c => c.CaseStage)
                   .ThenInclude(cs => cs.Case)
                       .ThenInclude(c => c.CasePersons)
                           .ThenInclude(cp => cp.Litigant)
              .Include(c => c.CaseStage)
                 .ThenInclude(cs => cs.LKPleadingStage)
              .Include(c => c.CaseStage)
                 .ThenInclude(cs => cs.CaseStageSessions)
              .FirstOrDefaultAsync(cancellationToken);
            if (CaseStageSession == null) return Result<AddJudgementFileResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);

            var caseStage = CaseStageSession.CaseStage;
            if (caseStage == null) return Result<AddJudgementFileResponse>.Error(_sharedLocalizer["CaseStageNotFound"]);
            var currentCase = caseStage.Case;
            if (currentCase == null)
            {
                return Result<AddJudgementFileResponse>.Error(_sharedLocalizer["CaseNotFound"]);
            }


            var oppositeStageType = caseStage.IsExecution ?
                 StageTeamMemberType.Pleading
                : StageTeamMemberType.Execution;

            var activeMember = currentCase.CaseTeamMembers
                .FirstOrDefault(m => m.IsActive
                                  && m.teamMemberChangeType == TeamMemberChangeType.Main
                                  && m.StageTeamMemberType != oppositeStageType
                                  && m.CaseMemberProgress == CaseMemberProgress.InProgress && m.TeamMemberType == TeamMemberType.LegalRepresntor);

            if (activeMember == null)
                return Result<AddJudgementFileResponse>.Error(
                    _sharedLocalizer["LegalRepresntorOnlyCanTakeAction"]);

            var filePath = string.Empty;
            var fileName = string.Empty;
            if (attachmentDto.AttachmentFile != null)
            {
                filePath = await Upload.UploadFileSmartAsync(attachmentDto.AttachmentFile, _hosting, $"Share/{Guid.NewGuid()}ShareAttachments");
            }
            else
            {
                filePath = attachmentDto.FileUrl;
            }

            if (string.IsNullOrEmpty(filePath))
            {
                return Result<AddJudgementFileResponse>.Error(_sharedLocalizer["MustAddAttachmentOrFileURL"]);
            }

            //var CaseStageSession = await _unitOfWork.Repository<_4EPlatform.Domain.Models.SessionModels.CaseStageSession>().GetAllAsTracking(x => x.Id == attachmentDto.CaseStageSessionId)
            //    .FirstOrDefaultAsync(cancellationToken);
            if (CaseStageSession == null) return Result<AddJudgementFileResponse>.Error(_sharedLocalizer["CaseStageSessionNotFound"]);


            var attachment = new CaseStageAttachment
            {
                Description = attachmentDto.Description,
                FileName = Upload.GetFileName(attachmentDto.FileName),
                LkSecretLevelId = attachmentDto.LkSecretLevelId,
                Name = attachmentDto.Name,
                LkAttachmentTypeId = attachmentDto.LkAttachmentTypeId,
                Note = attachmentDto.Note,
                CaseStageId = CaseStageSession.CaseStageId,
                CaseStageSessionId = attachmentDto.CaseStageSessionId,
                FileUrl = filePath,
                IsJudgementFile = true,
                SourceType = attachmentDto.SourceType,
            };

            if (caseStage?.LKPleadingStage?.pleadingType == pleadingType.High)
            {
                currentCase.IsFinished = true;
                //if (caseStage.IsExecution == false)
                //{
                //    currentCase.CaseStatus = CaseStatus.AwaitingFinalReport;
                //}

                currentCase.RegulatoryDurationId = null;
                currentCase.FromRegulatoryDuration = null;
                currentCase.ToRegulatoryDuration = null;
            }
            else
            {
                var regulatoryDuration = await _unitOfWork.Repository<RegulatoryDuration>()
                    .GetAllAsNoTracking(x => x.State != State.Deleted && x.regulatoryDurationType == RegulatoryDurationType.ObjectionPeriod)
                    .FirstOrDefaultAsync(cancellationToken);

                currentCase.RegulatoryDurationId = regulatoryDuration?.Id;
                currentCase.FromRegulatoryDuration = DateTime.Now;
                currentCase.ToRegulatoryDuration = regulatoryDuration != null ? DateTime.Now.AddDays((double)regulatoryDuration.NumberOfDays) : (DateTime?)null;
                caseStage.CaseStageStatus = CaseStageStatus.Finished;
                caseStage.FinishedDate = DateTime.Now;
            }

            await _unitOfWork.Repository<CaseStageAttachment>().AddAsync(attachment);


            var result = await HandleJudgmentFile(caseStage, currentCase, activeMember, cancellationToken);
            if (result.IsError())
            {
                return Result<AddJudgementFileResponse>.Error(new ErrorList(result.Errors));
            }

            await _unitOfWork.Repository<Case>().UpdateAsync(currentCase);
            await _unitOfWork.Repository<_4EPlatform.Domain.Models.CaseModels.CaseStage>().UpdateAsync(caseStage);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            var receivers = currentCase.CaseTeamMembers
                .Where(x => x.IsActive
                         && x.UserId.HasValue
                         && x.UserId.Value != Guid.Empty
                         && x.StageTeamMemberType != oppositeStageType
                         && (x.TeamMemberType == TeamMemberType.LegalSupervisor
                          || x.TeamMemberType == TeamMemberType.LegalSecretary
                          || x.TeamMemberType == TeamMemberType.LegalStudy
                          || x.TeamMemberType == TeamMemberType.Legalparticipant
                          || x.TeamMemberType == TeamMemberType.LegalCertified
                          || x.TeamMemberType == TeamMemberType.LegalRepresntor))
                .Select(x => x.UserId.Value.ToString())
                .Distinct()
                .ToList();

            var partiesText = string.Join("\n", currentCase.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
            {
                CasePersonType.Plaintiff => "المدعي",
                CasePersonType.Defendant => "المدعى عليه",
                CasePersonType.Others => "طرف ثالث",
                _ => "أخرى"
            }}: {x.Litigant?.Name}"));

            var lastSessionReport = CaseStageSession.SessionReport?
                .OrderByDescending(a => a.CreatedOn)
                .FirstOrDefault();

            var judgmentType = lastSessionReport?.SummeryJudgmenType switch
            {
                SummeryJudgmenType.Refarral => "إحالة",
                SummeryJudgmenType.Return => "رد",
                _ => lastSessionReport?.SummeryJudgmenType?.ToString() ?? string.Empty
            };

            var judgmentSummary = lastSessionReport?.JudgmentComment ?? string.Empty;

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = new List<DynamicFields>
                {
                    NotificationFieldHelper.CreateField(NotificationFieldType.CaseNumber, currentCase.Code),
                    NotificationFieldHelper.CreateField(NotificationFieldType.JudgmentType, judgmentType),
                    NotificationFieldHelper.CreateField(NotificationFieldType.JudgmentSummary, judgmentSummary),
                    NotificationFieldHelper.CreateField(NotificationFieldType.Parties, partiesText),
                    NotificationFieldHelper.CreateField(NotificationFieldType.CaseSubjectSummary, currentCase.SummaryOfTheLawsuit ?? string.Empty),
                    NotificationFieldHelper.CreateField(NotificationFieldType.EventDate, DateTime.Now.ToString("dd/MM/yyyy")),
                    NotificationFieldHelper.CreateField(NotificationFieldType.EventTime, DateTime.Now.ToString("hh:mm tt")),
                },
                Receivers = receivers,
                ActionType = ActionType.AddJudgmentCopy,
                CaseId = currentCase.Id
            };
            await _notificationClient.SendDynamicNotifications(NotificationReq,_loggedInUser);


            var response = new AddJudgementFileResponse
            {
                AddJudgementFileDto = new AddJudgementFileResponseDto
                {
                    Id = attachment.Id,
                }
            };

            return Result<AddJudgementFileResponse>.Success(response, _sharedLocalizer["CreatedSuccessfully"]);
        }

        public async Task<Result> HandleJudgmentFile(Domain.Models.CaseModels.CaseStage caseStage, Case @case, CaseTeamMember LegalRepresntor, CancellationToken cancellationToken)
        {
            var stageSessionId = caseStage.CaseStageSessions
                .OrderByDescending(x => x.CreatedOn)
                .Select(s => new
                {
                    s.Id,
                })
                .FirstOrDefault();

            if (stageSessionId == null) return Result.Error(_sharedLocalizer["CaseStageSessionNotFound"]);

            var judgmentRequest = await _unitOfWork.Repository<SessionReport>()
                   .GetAllAsNoTracking(s => s.CaseStageSessionId == stageSessionId.Id)
                   .Select(s => new JudgmentRequest
                   {
                       SummeryJudgmenType = s.SummeryJudgmenType,
                       CaseResult = s.CaseResult,
                       JudgmentComment = s.JudgmentComment,
                       JudmentStatus = s.JudmentStatus
                   })
                   .FirstOrDefaultAsync();

            if (judgmentRequest == null) return Result.Error(_sharedLocalizer["SessionReportNotFound"]);

            HandleJudgmentFile handleJudgmentFile = new HandleJudgmentFile(_unitOfWork, _notificationClient);
            var result = await handleJudgmentFile.HandleAsync(judgmentRequest, caseStage, @case, LegalRepresntor, cancellationToken);
            return result;
        }
    }
}
