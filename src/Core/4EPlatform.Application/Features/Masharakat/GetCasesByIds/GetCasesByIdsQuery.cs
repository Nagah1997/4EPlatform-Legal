namespace _4EPlatform.Application.Features.Masharakat.GetCasesByIds
{
    public class GetCasesByIdsQuery : IRequest<Result<List<GetCasesByIdsResponse>>>
    {
        public List<Guid> Ids { get; set; } = new List<Guid>();
    }
}
