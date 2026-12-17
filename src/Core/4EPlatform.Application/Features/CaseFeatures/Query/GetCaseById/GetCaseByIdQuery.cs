namespace _4EPlatform.Application.Features.CaseFeatures.Query.GetCaseById
{
    public class GetCaseByIdQuery : IRequest<Result<GetCaseByIdResponse>>
    {
        public Guid Id { get; set; }

        public GetCaseByIdQuery(Guid id)
        {
            Id = id;
        }

    }
}
