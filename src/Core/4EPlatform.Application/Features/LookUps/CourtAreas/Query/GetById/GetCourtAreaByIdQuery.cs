namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetById
{
    public class GetCourtAreaByIdQuery : IRequest<Result<GetCourtAreaByIdResponse>>
    {

        public Guid? Id { get; set; }
        public GetCourtAreaByIdRequest requestdto { get; set; }

        public GetCourtAreaByIdQuery(Guid id, GetCourtAreaByIdRequest Requestdto)
        {
            Id = id;
            requestdto = Requestdto;
        }

    }
}

