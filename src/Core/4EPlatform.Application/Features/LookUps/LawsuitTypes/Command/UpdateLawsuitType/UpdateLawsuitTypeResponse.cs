namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;

public class UpdateLawsuitTypeResponse
{
    public UpdateLawsuitTypeDTO DTO { get; set; }
}
public class UpdateLawsuitTypeDTO
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
}