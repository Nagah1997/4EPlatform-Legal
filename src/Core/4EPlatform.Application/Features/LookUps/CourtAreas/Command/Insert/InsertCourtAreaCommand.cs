namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature
{
    public class InsertCourtAreaCommand : IRequest<Result<InsertCourtAreaResponse>>
    {
        public InsertCourtAreaRequest Dto { get; set; }

        public InsertCourtAreaCommand(InsertCourtAreaRequest dto)
        {
            Dto = dto;
        }

    }
    
    }

