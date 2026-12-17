
namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update
{
    public class UpdateCourtTypeCommand : IRequest<Result<UpdateCourtTypeResponse>>
    {
        public UpdateCourtTypeCommand(Guid id, UpdateCourtTypeRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public UpdateCourtTypeRequest dto { get; set; }

    }
    
    }

