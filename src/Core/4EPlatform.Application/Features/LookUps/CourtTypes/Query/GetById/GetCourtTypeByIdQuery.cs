namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetById
{
    public class GetCourtTypeByIdQuery : IRequest<Result<GetCourtTypeByIdResponse>>
    {

        public Guid? Id { get; set; }
        public GetCourtTypeByIdRequest requestdto { get; set; }

        public GetCourtTypeByIdQuery(Guid id, GetCourtTypeByIdRequest Requestdto)
        {
            Id = id;
            requestdto = Requestdto;
        }

    }
}
