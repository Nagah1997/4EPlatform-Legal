namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature.Query.GetByLkCourtTypeId
{
    public class GetCourtAreaByCourtTypeIdQuery : IRequest<Result<GetCourtAreaByCourtTypeIdResponse>>
    {

        public Guid? LKCourtTypeId { get; set; }
        public GetCourtAreaByCourtTypeIdRequest requestdto { get; set; }

        public GetCourtAreaByCourtTypeIdQuery(Guid Id,GetCourtAreaByCourtTypeIdRequest Requestdto)
        {
            LKCourtTypeId=Id;
            requestdto = Requestdto;
        }
    
        
    }
}
