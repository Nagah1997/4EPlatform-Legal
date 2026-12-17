using _4EPlatform.Application.ClientGrpc.NotificationClient;
using _4EPlatform.Application.ClientGrpc.User;
using _4EPlatform.Application.Features.Cases.AttachmentCases.Commands.DeleteAttachmentCase;
using _4EPlatform.Application.IClientGrpc.Document;
using _4EPlatform.Application.Resources;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using Ardalis.Result;
using MediatR;
using Microsoft.Extensions.Localization;

namespace _4EPlatform.Application.Features.Cases.AttachmentCases.Commands.DeleteAttachmentCase;

public class DeleteAttachmentCaseCommandHandler(
    IUnitOfWork _unitOfWork,
    IStringLocalizer<SharedResource> _sharedLocalizer,
    IDocumentClient documentClient,
    INotificationClient _notificationClient, IHttpContextAccessor httpContextAccessor)
    : IRequestHandler<DeleteAttachmentCaseCommand, Result<DeleteAttachmentCaseResponse>>
{

    private readonly Guid _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

    /// <summary>
    /// Handles the deletion of a case attachment (Soft Delete).
    /// Validates the request to ensure:
    /// - The attachment exists
    /// </summary>
    /// <param name="request">The command containing the AttachmentCaseId for deletion.</param>
    /// <param name="cancellationToken">Token to monitor for cancellation requests.</param>
    /// <returns>
    /// A Result containing DeleteAttachmentCaseResponse on success,
    /// or validation errors if the operation fails.
    /// </returns>
    public async Task<Result<DeleteAttachmentCaseResponse>> Handle( DeleteAttachmentCaseCommand request, CancellationToken cancellationToken)
    {
        var validator = new DeleteAttachmentCaseValidator(_sharedLocalizer, _unitOfWork);
        var validation = validator.Validate(request.Request);
        if (!validation.IsValid)
            return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

        var attachment = _unitOfWork.Repository<Domain.Models.CaseModels.AttachmentCase>()
            .GetAllAsNoTracking(x => x.Id == request.Request.Id)
            .FirstOrDefault();

        if (attachment is null)
            return Result<DeleteAttachmentCaseResponse>.NotFound(_sharedLocalizer["NotFound"]);

        attachment.State = State.Deleted;
        _unitOfWork.Repository<Domain.Models.CaseModels.AttachmentCase>().UpdateAsync(attachment);

        var Case = attachment.Case;
        var LegalSupervisor = Case?.CaseTeamMembers.Where(a=>a.TeamMemberType == TeamMemberType.LegalSupervisor&&a.IsActive == true).FirstOrDefault();
        await _unitOfWork.SaveChangesAsync();

        bool validateDeleteFiles = await ValidateDeleteFiles(attachment);

        if (!validateDeleteFiles)
        {
            return Result<DeleteAttachmentCaseResponse>.Error(_sharedLocalizer["FileDeleteFailed"]);
        }
        await _unitOfWork.CommitAsync();

       

        if (Case != null)
        {
            await SendDynamicNotifications(attachment, Case, LegalSupervisor);
        }

        return Result<DeleteAttachmentCaseResponse>.Success(
            new DeleteAttachmentCaseResponse { Id = request.Request.Id },
            _sharedLocalizer["DeletedSuccessfully"]);
    }

    private  async Task SendDynamicNotifications(AttachmentCase attachment, Case? Case, CaseTeamMember? LegalSupervisor)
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

    private async Task<bool> ValidateDeleteFiles(AttachmentCase attachment)
    {
        return await documentClient.ValidateDeleteFiles(new CheckDeleteFileGrpc.CheckDeleteFilesRequest
        {
            Requests = { new CheckDeleteFileGrpc.DeleteFileRequest
            {
                DocumentID = attachment.Id.ToString(),
                RefranceID = attachment.CaseId.ToString(),
            } }
        });
    }
}