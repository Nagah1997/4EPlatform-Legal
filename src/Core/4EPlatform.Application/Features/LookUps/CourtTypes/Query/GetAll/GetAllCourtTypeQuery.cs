


namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Query.GetAll
{
    public class GetAllCourtTypeQuery : IRequest<Result<GetAllCourtTypeResponse>>
    {
        public GetAllCourtTypeRequest requestdto { get; set; }

        public GetAllCourtTypeQuery(GetAllCourtTypeRequest Requestdto)
        {
            requestdto = Requestdto;
        }
    
    
    }
}
