using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.UpdateCaseDirection;

public class UpdateCaseDirectionCommand : IRequest<Result<UpdateCaseDirectionResponse>>
{
    public UpdateCaseDirectionRequest Request { get; set; }

    public UpdateCaseDirectionCommand(UpdateCaseDirectionRequest request)
    {
        Request = request;
    }
}