namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Delete
{
    public class DeleteCourtAreaCommand : IRequest<Result<DeleteCourtAreaResponse>>
    {

        public Guid Id { get; set; }
        public DeleteCourtAreaCommand(Guid id)
        {
            Id = id;
        }

    }
}
