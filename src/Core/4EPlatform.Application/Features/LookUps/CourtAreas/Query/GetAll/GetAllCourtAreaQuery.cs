


namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Query.GetAll
{
    public class GetAllCourtAreaQuery : IRequest<Result<GetAllCourtAreaResponse>>
    {
        public GetAllCourtAreaRequest requestdto { get; set; }

        public GetAllCourtAreaQuery(GetAllCourtAreaRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    }
}
