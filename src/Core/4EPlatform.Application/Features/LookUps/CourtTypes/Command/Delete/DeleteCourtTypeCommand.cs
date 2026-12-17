

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Delete
{
    public class DeleteCourtTypeCommand : IRequest<Result<DeleteCourtTypeResponse>>
    {

        public Guid Id { get; set; }
        public DeleteCourtTypeCommand(Guid id)
        {
            Id = id;
        }

    
    }
}
