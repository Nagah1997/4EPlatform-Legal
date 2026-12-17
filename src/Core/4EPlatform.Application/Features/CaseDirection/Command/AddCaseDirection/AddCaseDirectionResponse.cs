namespace _4EPlatform.Application.Features.Settings.CaseDirections.Commands.AddCaseDirection;

public class AddCaseDirectionResponse
{
    public AddCaseDirectionDto Data { get; set; }
}

public class AddCaseDirectionDto
{
    public Guid Id { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameAr { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string NameEn { get; set; }
}