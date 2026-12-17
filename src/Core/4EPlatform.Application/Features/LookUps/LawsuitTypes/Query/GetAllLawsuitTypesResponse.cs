using _4EPlatForm.Infrastrucure.Pagination;
namespace _4EPlatform.Application.Features.LookUps.LawsuitTypes.Query;

public class GetAllLawsuitTypeResponse : ResponsePagination
{
    public DateTime? LastUpdated { get; set; }
    public List<GetAllLawsuitTypeResponseDTO> dto { get; set; }
}
public class GetAllLawsuitTypeResponseDTO
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public bool IsSeed { get; set; }
    public DateTime CreateOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}