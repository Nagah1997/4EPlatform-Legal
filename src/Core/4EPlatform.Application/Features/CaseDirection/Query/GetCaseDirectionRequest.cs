namespace _4EPlatform.Application.Features.CaseDirection.Query;

public class GetCaseDirectionRequest
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? SearchTerm { get; set; }
}