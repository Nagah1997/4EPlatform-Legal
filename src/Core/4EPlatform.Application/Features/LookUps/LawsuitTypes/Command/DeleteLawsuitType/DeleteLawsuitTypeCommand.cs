namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.DeleteLawsuitType;

public class DeleteLawsuitTypeCommand : IRequest<Result<DeleteLawsuitTypeResponse>>
{
    public DeleteLawsuitTypeRequest Request { get; set; }
    public DeleteLawsuitTypeCommand(DeleteLawsuitTypeRequest request) => Request = request;
}