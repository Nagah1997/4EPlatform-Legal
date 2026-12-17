namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.UpdateLawsuitType;

public class UpdateLawsuitTypeRequest
{
    public Guid Id { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameEn { get; set; } 
}