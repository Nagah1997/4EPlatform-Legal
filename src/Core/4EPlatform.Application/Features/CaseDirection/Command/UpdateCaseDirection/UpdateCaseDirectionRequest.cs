namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.UpdateCaseDirection;

public class UpdateCaseDirectionRequest
{
    public Guid Id { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameEn { get; set; }
}