namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;

public class AddLawsuitTypeCommand : IRequest<Result<AddLawsuitTypeResponse>>
{
    public AddLawsuitTypeRequest Request { get; set; }
    public AddLawsuitTypeCommand(AddLawsuitTypeRequest request) => Request = request;
}