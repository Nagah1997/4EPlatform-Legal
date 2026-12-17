namespace _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;

public class GetAllLawsuitTypesRequest
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    [PreventInjection(allowNewLines: true)]
    public string? SearchTerm { get; set; }
}