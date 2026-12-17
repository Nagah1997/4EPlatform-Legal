using _4EPlatform.Application.Features.CaseNewspaperFeature.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using UploadHelper.Helpers;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreateCourtResponse
{
    public class CreateCourtResponseHandelr : IRequestHandler<CreateCourtResponseCommand, Result<CreateCourtResponseRsponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _ResourceLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly IUserClient _userClient;
        private readonly ILookupClient _lookUpsServiceProto;
        private readonly IValidateUserLevelSecret _validateUserLevelSecret;
        private readonly ILoginUserValidation loginUserValidation;
        private readonly INotificationClient _notificationClient;

        public CreateCourtResponseHandelr(IUnitOfWork unitOfWork,
                                       IWebHostEnvironment hosting,
                                       IStringLocalizer<SharedResource> ResourceLocalizer,
                                       IMapper mapper,
                                       IHttpContextAccessor _httpContextAccessor,
                                       IUserClient userClient,
                                       ILookupClient lookUpsServiceProto,
                                       IValidateUserLevelSecret validateUserLevelSecret,
                                       ILoginUserValidation loginUserValidation,
                                       INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _ResourceLocalizer = ResourceLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _userClient = userClient;
            _lookUpsServiceProto = lookUpsServiceProto;
            _validateUserLevelSecret = validateUserLevelSecret;
            this.loginUserValidation = loginUserValidation;
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Creates a court response for a specific case by validating the request data,
        /// uploading the attached file, and recording the response as a case newspaper entry.
        /// Additionally, it updates the related case status and the assigned team member's progress
        /// based on the business rules.
        /// </summary>
        /// <param name="request">The command containing the court response data, including case identifier, stage, file, and notes.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A result indicating the success or failure of the operation,
        /// along with any validation or business rule errors if applicable.
        /// </returns>
        public async Task<Result<CreateCourtResponseRsponse>> Handle(CreateCourtResponseCommand request, CancellationToken cancellationToken)
        {
            var validation = new CreateCourtResponseRequestDtoValidation(_ResourceLocalizer);
            var validationResult = validation.Validate(request._request);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var FilePath = await Upload.UploadFileSmartAsync(request._request.File, _hosting, $"CourtResponse");

            var CurrentCase = await _unitOfWork.Repository<Case>().
                                                GetAllAsTracking(a => a.Id == request._request.CaseId).
                                                FirstOrDefaultAsync();

            if (CurrentCase == null)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["CaseNotFound"] }));

            var caseStage = CurrentCase.CaseStages
                .FirstOrDefault(a => a.Id == request._request.CaseStageId);

            if (caseStage is null)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["CaseStageNotFound"] }));

            
            var caseStatusType = caseStage.LkCaseStatus.LkCaseStatusType;


            if (caseStatusType != LkCaseStatusType.Requset)
                return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["CaseStageRequest"] }));
                   

            var NewsPaper = new CaseNewsPaper
            {
                IsFinished = false,
                FilePath = FilePath,
                Note = request._request.Note,
                CaseNewsPaperType = CaseNewsPaperType.ExecutionCourtRelpy,
                SourceType = SourceType.Court,
                CaseStageId = caseStage.Id,
                CaseId = request._request.CaseId,
            };

            await _unitOfWork.Repository<CaseNewsPaper>().AddAsync(NewsPaper);




            
            var CaseTeamMember = CurrentCase.CaseTeamMembers.FirstOrDefault(a => a.IsActive == true &&
                                                     a.teamMemberChangeType == TeamMemberChangeType.Main &&
                                                     a.TeamMemberType == TeamMemberType.LegalStudy);
            if (request._request.IsChangeRequestType)
            {


                if (caseStage.IsExecution == true)
                {
                    CurrentCase.ExecutionStatus = ExecutionStatus.EnterRequest;

                }
                else
                {
                    CurrentCase.PleadingStatus = PleadingStatus.EnterRequest;

                }

                var StageNewspaper = caseStage.CaseNewsPapers.FirstOrDefault(a => a.CaseNewsPaperType == CaseNewsPaperType.NewPaper);

                if (StageNewspaper is null)
                    return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["CaseStageNewspaperNotFound"] }));
            
                if (CaseTeamMember == null)
                    return Result.Error(new ErrorList(new List<string> { _ResourceLocalizer["ActiveLegalStudyNotFound"] }));

                CaseTeamMember.CaseMemberProgress = CaseMemberProgress.InProgress;
                await _unitOfWork.Repository<CaseTeamMember>().UpdateAsync(CaseTeamMember);


                StageNewspaper.CaseTeamMemberId = CaseTeamMember.Id;
                StageNewspaper.CaseStatus = CaseStatus.UnderStudy;
                StageNewspaper.IsFinished = false;
               
                StageNewspaper.Case.CaseStatus = CaseStatus.UnderStudy;

                await _unitOfWork.Repository<CaseNewsPaper>().UpdateAsync(StageNewspaper);

                await _unitOfWork.Repository<History>().AddAsync(new History
                {
                    CaseId = CurrentCase.Id,
                    CaseNewsPaperId = StageNewspaper.Id,
                    Note = request._request.Note,
                    Action = HistoryAction.Completion,
                });

            }

            await _unitOfWork.Repository<Case>().UpdateAsync(CurrentCase);

            await _unitOfWork.Repository<History>().AddAsync(new History
            {
                CaseId = CurrentCase.Id,
                CaseNewsPaperId = NewsPaper.Id,
                Note = request._request.Note,
                Action = HistoryAction.CourtReplay,
            });


            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var Recivers = new List<string>()
            {
                CaseTeamMember.Id.ToString()
            };

            await _notificationClient.SendManyNotifications(NotificationHelper.CreateCaseNotification(CaseNotificationType.CreateCourtResponse, Recivers, NewsPaper.Id, _loggedInUser.ToString()));



            return Result<CreateCourtResponseRsponse>.Success(new CreateCourtResponseRsponse { }, _ResourceLocalizer["CreatedSuccessfully"]);

        }
    }
}
