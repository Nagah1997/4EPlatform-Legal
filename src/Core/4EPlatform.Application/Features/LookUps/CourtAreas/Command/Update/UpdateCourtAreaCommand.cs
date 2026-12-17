namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Update
{
    public class UpdateCourtAreaCommand : IRequest<Result<UpdateCourtAreaResponse>>
    {
        public UpdateCourtAreaCommand(Guid id, UpdateCourtAreaRequest dto)
        {
            Id = id;
            this.dto = dto;
        }

        public Guid Id { get; set; }

        public UpdateCourtAreaRequest dto { get; set; }


    }
}
