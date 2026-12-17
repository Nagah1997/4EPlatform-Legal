namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;

public class AddLawsuitTypeResponse
{
    public AddLawsuitTypeResponseDTO LawsuitTypeDTO { get; set; }
}
public class AddLawsuitTypeResponseDTO {
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
}