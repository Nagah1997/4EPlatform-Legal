namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;

public class UpdateLawsuitTypeCommand : IRequest<Result<UpdateLawsuitTypeResponse>>
{
    public UpdateLawsuitTypeRequest Request { get; set; }
    public UpdateLawsuitTypeCommand(UpdateLawsuitTypeRequest request) => Request = request;
}