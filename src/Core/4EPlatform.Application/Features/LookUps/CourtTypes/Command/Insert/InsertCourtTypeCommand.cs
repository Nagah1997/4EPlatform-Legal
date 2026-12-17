

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Insert
{
    public class InsertCourtTypeCommand : IRequest<Result<InsertCourtTypeResponse>>
    {
        public InsertCourtTypeRequest Dto { get; set; }

        public InsertCourtTypeCommand(InsertCourtTypeRequest dto)
        {
            Dto = dto;
        }
    
    }
}
