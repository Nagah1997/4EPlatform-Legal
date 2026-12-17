using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Cases.AttachmentCases.Commands.DeleteAttachmentCase;

public class DeleteAttachmentCaseCommand : IRequest<Result<DeleteAttachmentCaseResponse>>
{
    public DeleteAttachmentCaseRequest Request { get; set; }

    public DeleteAttachmentCaseCommand(DeleteAttachmentCaseRequest request)
    {
        Request = request;
    }
}