namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Commands.AddLawsuitType;

public class AddLawsuitTypeRequest
{
    [PreventInjection(allowNewLines: true)]
    public string NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameEn { get; set; }
}