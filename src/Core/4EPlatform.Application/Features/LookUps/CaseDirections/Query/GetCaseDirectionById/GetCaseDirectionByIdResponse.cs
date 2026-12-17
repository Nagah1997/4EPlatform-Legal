namespace _4EPlatform.Application.Features.Settings.CaseDirections.Queries.GetCaseDirectionById;

public class GetCaseDirectionByIdResponse
{
    public GetCaseDirectionByIdDto Data { get; set; }
}

public class GetCaseDirectionByIdDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsSeed { get; set; }
}