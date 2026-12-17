using _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase.Validation;
using _4EPlatform.Application.Helpers.TeamMemberHelper;
using _4EPlatform.Application.IClientGrpc.TemplateClient;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using static _4EPlatform.Application.Helpers.Notification.NotificationService;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ReferralCase
{
    public class ReferralCaseHandler : IRequestHandler<ReferralCaseCommand, Result<ReferralCaseResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IWebHostEnvironment _hosting;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITeamMemberRefeeral _teamMemberReferral;
        private readonly ITemplateClient _templateClient;
        private readonly INotificationClient _notificationClient;
        private readonly IPdfHelper _pdfHelper;
        public ReferralCaseHandler(
            IUnitOfWork unitOfWork,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment hosting,
            ITeamMemberRefeeral teamMemberReferral,
            ITemplateClient templateClient,
            INotificationClient notificationClient,
            IPdfHelper pdfHelper)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _hosting = hosting;
            _httpContextAccessor = httpContextAccessor;
            _teamMemberReferral = teamMemberReferral;
            _templateClient = templateClient;
            _notificationClient = notificationClient;
            _pdfHelper = pdfHelper;
        }

        /// <summary>
        /// Handles referral of a legal case to the next responsible party, updating case status and team member progress, then sending relevant notifications.
        /// </summary>
        public async Task<Result<ReferralCaseResponse>> Handle(ReferralCaseCommand request, CancellationToken cancellationToken)
        {
            /// <summary>
            /// Handles the referral process for a case session report.
            /// 
            /// This method validates the incoming request, ensures the case exists,
            /// and determines the current user's role within the case team.
            /// Based on the user's role, it updates the case status and progresses
            /// the workflow to the next team member.
            /// 
            /// If a referral note is provided, a new referral record is created
            /// and assigned to the next responsible team member. Additionally,
            /// a history record is logged to track the referral action.
            /// 
            /// Finally, all updates are persisted, including case status changes,
            /// team member progress updates, and referral/history records.
            /// </summary>
            /// <param name="request">
            /// Contains the case identifier and optional referral note.
            /// </param>
            /// <param name="cancellationToken">
            /// Token to monitor for cancellation requests.
            /// </param>
            /// <returns>
            /// A result indicating success with a confirmation message,
            /// or an error result containing validation or processing issues.
            /// </returns>
            /// <exception cref="KeyNotFoundException">
            /// Thrown if the specified case does not exist.
            /// </exception>
            /// <exception cref="UnauthorizedAccessException">
            /// Thrown if the logged-in user is not authorized to perform the referral action.
            /// </exception>
            /// 

            if (request == null)
            {
                return Result<ReferralCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["RequestCannotBeNull"] }));
            }

            var validator = new ReferralSessionReportValidator(_unitOfWork, _sharedLocalizer, _httpContextAccessor);
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<ReferralCaseResponse>.Error(new ErrorList(errors));
            }
            var CurentMemberReferral = await _teamMemberReferral.GetRoleForLogiinUser(request.Request.CaseId);

            var caseCheck = await _unitOfWork.Repository<Case>()
                .GetAllAsTracking(x => x.Id == request.Request.CaseId && x.State != State.Deleted)
                .Include(x => x.CaseTeamMembers)
                .Include(x => x.CasePersons)
                    .ThenInclude(p => p.Litigant)
                .FirstOrDefaultAsync(cancellationToken);
            if (caseCheck == null)
                return Result<ReferralCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["CaseNotFound"] }));
            CaseTeamMember? NotificationReciever = new();
            var teamMembers = caseCheck.CaseTeamMembers.ToList();

            var teamMember = teamMembers?.FirstOrDefault(x => x.UserId == _loggedInUser && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
            var nextMember = new CaseTeamMember();

            var FinalReport = await _unitOfWork.Repository<CaseNewsPaper>()
                .GetAllAsTracking(x => x.CaseId == request.Request.CaseId
                                         && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport
                                         && x.State != State.Deleted)
                .Include(x => x.CaseNewsPaperDepartments)
                    .ThenInclude(d => d.CaseNewsPaperFields)
                        .ThenInclude(f => f.CaseNewsPaperFieldOptins)
                .FirstOrDefaultAsync(cancellationToken);

            if (FinalReport == null)
            {
                return Result<ReferralCaseResponse>.Error(
                    new ErrorList(new List<string> { _sharedLocalizer["FinalReportNotAddedYet"] }));
            }
            if (teamMember?.TeamMemberType == TeamMemberType.LegalSecretary)
            {
                caseCheck.CaseStatus = CaseStatus.ReviewingFinalReport;
                FinalReport.CaseStatus = CaseStatus.ReviewingFinalReport;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;

                var supervisorMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                if (supervisorMember != null)
                {
                    supervisorMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                }
                nextMember = supervisorMember ?? teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor && x.State != State.Deleted);
                NotificationReciever = nextMember;

                if (FinalReport.CaseNewsPaperDepartments != null && FinalReport.CaseNewsPaperDepartments.Count > 0 && _templateClient != null)
                {
                    var departmentIds = FinalReport.CaseNewsPaperDepartments.Select(x => x.DepartmentIdentity.ToString()).ToList();

                    var fieldIds = FinalReport.CaseNewsPaperDepartments.SelectMany(x => x.CaseNewsPaperFields).Select(x => x.FiledIdentity.ToString()).ToList();

                    var optionIds = FinalReport.CaseNewsPaperDepartments.SelectMany(x => x.CaseNewsPaperFields).SelectMany(x => x.CaseNewsPaperFieldOptins).Select(x => x.Id.ToString()).ToList();

                    var templateResponse = await _templateClient.GetDepartmentDataByIds(departmentIds, fieldIds, optionIds);

                    if (templateResponse?.Fields != null)
                    {
                        var requiredFields = templateResponse.Fields.Where(f => f.IsRequired == true).ToList();

                        var requiredFieldsData = FinalReport.CaseNewsPaperDepartments.SelectMany(d => d.CaseNewsPaperFields).Where(f => requiredFields.Select(r => r.Id.ToString()).Contains(f.FiledIdentity.ToString())).ToList();

                        if (requiredFieldsData.Count > 0)
                        {
                            var errors = new List<Error>();
                            foreach (var field in requiredFields)
                            {
                                errors.Add(new Error
                                {
                                    fieldID = field.Id.ToString(),
                                    ErrorMessageAr = field.MessageError,
                                });
                            }
                            return Result<ReferralCaseResponse>.Success(new ReferralCaseResponse { Errors = errors });
                        }
                    }
                }
            }
            else if (teamMember?.TeamMemberType == TeamMemberType.LegalSupervisor)
            {
                caseCheck.CaseStatus = CaseStatus.UnderArchiving;
                FinalReport.CaseStatus = CaseStatus.UnderArchiving;
                teamMember.CaseMemberProgress = CaseMemberProgress.Finished;

                var technicalMember = teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted && x.teamMemberChangeType == TeamMemberChangeType.Main && x.IsActive == true && x.StageTeamMemberType != StageTeamMemberType.Execution);
                if (technicalMember != null)
                {
                    technicalMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                }
                nextMember = technicalMember ?? teamMembers.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.TechnicalOffice && x.State != State.Deleted);
                NotificationReciever = nextMember;
            }

            if (!string.IsNullOrWhiteSpace(request.Request.ReferralNote) && nextMember != null)
            {
                await _unitOfWork.Repository<CaseReferral>().AddAsync(new CaseReferral
                {
                    CaseId = caseCheck.Id,
                    Note = request.Request.ReferralNote,
                    MemberAction = MemberAction.Referral,
                    UserId = nextMember.UserId.GetValueOrDefault(),
                    TeamMemberType = nextMember.TeamMemberType,
                    FreomTeammemberType = CurentMemberReferral,
                    CreatedBy = _loggedInUser,
                    CreatedOn = DateTime.Now,
                    CaseNewsPaperID = FinalReport.Id
                });
            }
            var LastFinalReport = await _unitOfWork.Repository<CaseNewsPaper>().GetAllAsNoTracking(x => x.CaseId == caseCheck.Id && x.CaseNewsPaperType == CaseNewsPaperType.FinalReport)
                    .OrderByDescending(x => x.CreatedOn).FirstOrDefaultAsync(cancellationToken);

            // The final report whose Description is (re)written below; it is the one rendered to PDF on supervisor approval.
            CaseNewsPaper? reportToRender = FinalReport;

            if (request.Request.FianlReportNewsPaperId != null && request.Request.FianlReportNewsPaperId != Guid.Empty)
            {
                if (request.Request.FianlReportNewsPaperId == FinalReport.Id)
                {
                    FinalReport.Description = request.Request.NewsPaperTemplateContent ?? FinalReport.Description;
                    reportToRender = FinalReport;
                    await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(FinalReport);
                }
                else if (request.Request.FianlReportNewsPaperId == LastFinalReport?.Id)
                {
                    LastFinalReport.Description = request.Request.NewsPaperTemplateContent ?? LastFinalReport.Description;
                    reportToRender = LastFinalReport;
                    await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(LastFinalReport);
                }
                else
                {
                    var NewsPaperFinalReport = await _unitOfWork.Repository<CaseNewsPaper>().GetByIdAsync(request.Request.FianlReportNewsPaperId.Value);
                    if (NewsPaperFinalReport == null)
                    {
                        return Result<ReferralCaseResponse>.Error(new ErrorList(new List<string> { _sharedLocalizer["FinalReportNotFound"] }));
                    }
                    NewsPaperFinalReport.Description = request.Request.NewsPaperTemplateContent ?? NewsPaperFinalReport.Description;
                    reportToRender = NewsPaperFinalReport;
                    await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(NewsPaperFinalReport);
                }
            }

            // ── Generate the PDF BEFORE anything is persisted (UpdateRangeAsync below saves) ──
            // Supervisor approval moves the final report to UnderArchiving: an editor-based BOG report
            // (TemplateId != null) must never get there without its PDF, so a failure aborts the referral.
            string? generatedPdfPath = null;
            string? previousPdfPath = null;
            if (teamMember?.TeamMemberType == TeamMemberType.LegalSupervisor &&
                reportToRender != null &&
                reportToRender.SourceType == SourceType.BOG &&
                reportToRender.TemplateId != null &&
                !string.IsNullOrWhiteSpace(reportToRender.Description))
            {
                try
                {
                    generatedPdfPath = await _pdfHelper.GenerateAndSaveAsync(
                        reportToRender.Description, PdfHelper.FinalReportsFolder, _hosting, cancellationToken);
                }
                catch (Exception)
                {
                    return Result<ReferralCaseResponse>.Error(
                        new ErrorList(new List<string> { _sharedLocalizer["PdfGenerationFailed"] }));
                }

                previousPdfPath = reportToRender.FilePath;
                reportToRender.FilePath = generatedPdfPath;
            }

            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseId = caseCheck.Id,
                Note = request.Request.ReferralNote,
                Action = HistoryAction.Passing,
                ToTeamMemberId = nextMember?.Id,
                FromMemberType = teamMember?.TeamMemberType,
                CaseNewsPaperId = LastFinalReport?.Id ?? FinalReport.Id,
                TableName = "CaseNewsPaper",
                CreatedBy = _loggedInUser,
                CreatedOn = DateTime.Now,
            });
            try
            {
            await _unitOfWork.Repository<Case>().UpdateAsync(caseCheck);
            await _unitOfWork.Repository<CaseTeamMember>().UpdateRangeAsync(teamMembers);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            }
            catch
            {
                // Do not leave an orphaned PDF behind when the referral could not be persisted.
                if (generatedPdfPath != null)
                    _pdfHelper.DeleteGeneratedFile(generatedPdfPath, _hosting);
                throw;
            }

            // The report now points at the freshly generated PDF: remove a stale previous one.
            if (generatedPdfPath != null && !string.IsNullOrWhiteSpace(previousPdfPath) && previousPdfPath != generatedPdfPath)
                _pdfHelper.DeleteGeneratedFile(previousPdfPath, _hosting);

            var response = new ReferralCaseResponse();

            var receivers = NotificationReciever != null ? new List<string> { NotificationReciever.UserId?.ToString() ?? Guid.Empty.ToString() } : new List<string>();

            var partiesText = caseCheck.CasePersons != null
                ? string.Join("\n", caseCheck.CasePersons.Where(x => x.State != State.Deleted).Select(x => $"{x.CasePersonType switch
                { CasePersonType.Plaintiff => "المدعي", CasePersonType.Defendant => "المدعى عليه", CasePersonType.Others => "طرف ثالث", _ => "أخرى" }}: {x.Litigant?.Name ?? string.Empty}"))
                : string.Empty;

            var NotificationReq = new NotificationsDTO()
            {
                DynamicFields = new List<DynamicFields>
                {
                    new DynamicFields { FieldTitle = "رقم القضية", FieldValue = caseCheck.Code },
                    new DynamicFields { FieldTitle = "نص الإحالة", FieldValue = request.Request.ReferralNote ?? string.Empty },
                    new DynamicFields { FieldTitle = "الأطراف", FieldValue = partiesText },
                    new DynamicFields { FieldTitle = "ملخص موضوع الدعوى", FieldValue = caseCheck.SummaryOfTheLawsuit ?? string.Empty },
                    new DynamicFields { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                    new DynamicFields { FieldTitle = "وقت الحدث", FieldValue = DateTime.Now.ToString("hh:mm tt") },
                },
                Receivers = receivers,
                ActionType = ( NotificationReciever != null && NotificationReciever.TeamMemberType == TeamMemberType.LegalSupervisor) ? ActionType.TransferFinalReport : ActionType.ApproveFinalReport,
                CaseId = caseCheck.Id
            };
            await _notificationClient.SendDynamicNotifications(NotificationReq, _loggedInUser);

            return Result<ReferralCaseResponse>.Success(response, _sharedLocalizer["ReferralDoneSuccessfully"]);
        }
    }
}
