namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;

public class AddCaseDirectionCommand : IRequest<Result<AddCaseDirectionResponse>>
{
    public AddCaseDirectionRequest Request { get; set; }

    public AddCaseDirectionCommand(AddCaseDirectionRequest request)
    {
        Request = request;
    }
}