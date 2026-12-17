namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;

public class AddCaseDirectionRequest
{
    [PreventInjection(allowNewLines: true)]
    public string NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameEn { get; set; }
}