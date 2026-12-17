using _4EPlatForm.Infrastrucure.Pagination;

namespace _4EPlatform.Application.Features.Litigants.GetLitigants.Query
{
    public class GetLitigantsResponse : ResponsePagination
    {
        public List<LitigantItemDto> Litigants { get; set; }
    }

    public class LitigantItemDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? IdentityNumber { get; set; }
        public Guid? LKIdentityTypeId { get; set; }
        public string? IdentityTypeName { get; set; }
    }
}
