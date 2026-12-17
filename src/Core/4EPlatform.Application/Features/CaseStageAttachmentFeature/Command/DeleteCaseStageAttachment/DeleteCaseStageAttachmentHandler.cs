using _4EPlatform.Application.ClientGrpc.NotificationClient;
using _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.Validation;
using _4EPlatform.Application.Helpers.LoginUserValidation;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Features.CaseStageAttachmentFeature.Command.DeleteCaseStageAttachment
{

    public class DeleteCaseStageAttachmentHandler : IRequestHandler<DeleteCaseStageAttachmentCommand, Result<DeleteCaseStageAttachmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoginUserValidation _loginUserValidation;
        private Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _shareLocalizer;
        private readonly IDocumentClient _documentClient;
        private readonly INotificationClient _notificationClient;
        public DeleteCaseStageAttachmentHandler(IUnitOfWork unitOfWork, 
            ILoginUserValidation loginUserValidation, IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> shareLocalizer, IDocumentClient documentClient, INotificationClient notificationClient)
        {
            _unitOfWork = unitOfWork;
            _loginUserValidation = loginUserValidation;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _shareLocalizer = shareLocalizer;
            _documentClient = documentClient;
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Handles the deletion of a case stage attachment based on the specified command.
        /// </summary>
        /// <param name="request">The command containing the details of the case stage attachment to delete. Cannot be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns> The task result contains a Result object with a DeleteCaseStageAttachmentResponse 
        /// if the deletion is successful, or error information if the operation fails.</returns>
        public async Task<Result<DeleteCaseStageAttachmentResponse>> Handle(DeleteCaseStageAttachmentCommand request, CancellationToken cancellationToken)
        {
            //var validator = new DeleteCaseStageAttachmentValidation(_unitOfWork, _shareLocalizer, _loginUserValidation);
            //var validationResult = await validator.ValidateAsync(request);
            //if (!validationResult.IsValid)
            //{
            //    var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            //    return Result<DeleteCaseStageAttachmentResponse>.Error(new ErrorList(errors));
            //}

            var attachment = _unitOfWork.Repository<CaseStageAttachment>()
                          .GetAllAsTracking(x => x.Id == request.Request.AttachmentId)
                          .Include(x => x.CaseStage)
                          .ThenInclude(cs => cs.Case)
                          .ThenInclude(c => c.CaseTeamMembers)
                          .FirstOrDefault();

            if (attachment == null)
            {
                return Result<DeleteCaseStageAttachmentResponse>.NotFound(_shareLocalizer["NotFound"]);
            }

            var validateDeleteFiles = await ValidateDeleteFiles(new List<CaseStageAttachment> { attachment });
            if (!validateDeleteFiles)
            {
                return Result<DeleteCaseStageAttachmentResponse>.Error(_shareLocalizer["FileDeleteFailed"]);
            }

            attachment.State = State.Deleted;
            await _unitOfWork.Repository<CaseStageAttachment>().UpdateAsync(attachment);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

           await SendDynamicNotifications(attachment,
               attachment.CaseStage?.Case,
               attachment.CaseStage?.Case?.CaseTeamMembers?.FirstOrDefault(x => x.TeamMemberType == TeamMemberType.LegalSupervisor));
            return Result<DeleteCaseStageAttachmentResponse>.Success(new DeleteCaseStageAttachmentResponse(), _shareLocalizer["DeletedSuccessfully"]);
        }

        private async Task<bool> ValidateDeleteFiles(List<CaseStageAttachment> attachments)
        {
            var grpcRequest = new CheckDeleteFileGrpc.CheckDeleteFilesRequest();
            grpcRequest.Requests.AddRange(attachments.Select(a => new CheckDeleteFileGrpc.DeleteFileRequest
            {
                DocumentID = a.Id.ToString(),
                RefranceID = a.CaseStage.CaseId.ToString(),
            }));

            return await _documentClient.ValidateDeleteFiles(grpcRequest);
        }

        private async Task SendDynamicNotifications(CaseStageAttachment attachment, Case? Case, CaseTeamMember? LegalSupervisor)
        {
            var creationDate = DateTime.Now;
            var EventDateString = creationDate.ToString("yyyy-MM-dd");
            var EventTimeString = creationDate.ToString("HH:mm");
            var Litigants = Case?.CasePersons.Select(a => a.Litigant.Name).ToList();
            var SummaryOfTheLawsuit = Case?.SummaryOfTheLawsuit;
            var notification = new NotificationService.NotificationsDTO
            {
                ActionType = ActionType.DeleteDocumentFromCase,
                CaseId = Case.Id,
                Receivers = LegalSupervisor != null ? new List<string> { LegalSupervisor.UserId?.ToString() ?? Guid.Empty.ToString() } : new List<string>(),
                DynamicFields = new List<NotificationService.DynamicFields>
                {
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "رقم_القضية",
                        FieldValue = Case.Id.ToString()
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "تاريخ_الحدث",
                        FieldValue = EventDateString,
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "وقت_الحدث",
                        FieldValue = EventTimeString,
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "الأطراف",
                        FieldValue = String.Join(", ", Litigants),
                    },
                    new NotificationService.DynamicFields
                    {
                        FieldTitle = "ملخص_القضية",
                        FieldValue = SummaryOfTheLawsuit,
                    },
                     new NotificationService.DynamicFields
                    {
                        FieldTitle = "اسم_المستند",
                        FieldValue = attachment.FileName ?? "",
                    },
                       new NotificationService.DynamicFields
                    {
                        FieldTitle = "سبب_الحذف",
                        FieldValue = "",
                    }
                }
            };
            await _notificationClient.SendDynamicNotifications(notification, _loggedInUser);
        }
    }
}
