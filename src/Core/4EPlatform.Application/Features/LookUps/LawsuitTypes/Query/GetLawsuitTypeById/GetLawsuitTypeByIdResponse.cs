namespace _4EPlatform.Application.Features.Settings.LawsuitTypes.Queries.GetLawsuitTypeById;

public class GetLawsuitTypeByIdResponse
{
    public GetLawsuitTypeByIdDTO DTO { get; set; }
}

public class GetLawsuitTypeByIdDTO
{

    public Guid Id { get; set; }
    public string NameAr { get; set; }
    public string NameEn { get; set; }
    public bool IsSeed { get; set; }

}