namespace _4EPlatform.Application.Features.LookUps.RegulatoryDuration.Query.GetAll
{
    public class GetAllRegulatoryDurationQuery : IRequest<Result<GetAllRegulatoryDurationResponse>>
    {
        public GetAllRegulatoryDurationRequest requestdto { get; set; }

        public GetAllRegulatoryDurationQuery(GetAllRegulatoryDurationRequest Requestdto)
        {
            requestdto = Requestdto;
        }

    }
}

