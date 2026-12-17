using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.DeleteCaseDirection;

public class DeleteCaseDirectionCommand : IRequest<Result<DeleteCaseDirectionResponse>>
{
    public DeleteCaseDirectionRequest Request { get; set; }

    public DeleteCaseDirectionCommand(DeleteCaseDirectionRequest request)
    {
        Request = request;
    }
}