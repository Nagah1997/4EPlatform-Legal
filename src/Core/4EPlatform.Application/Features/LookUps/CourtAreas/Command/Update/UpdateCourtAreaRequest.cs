namespace _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Update
{
    public record UpdateCourtAreaRequest
    {
        [PreventInjection(allowNewLines: true)]
        public required string NameAr { get; init; }
        [PreventInjection(allowNewLines: true)]
        public required string NameEn { get; init; }
        public Guid? LKCourtTypeId { get; init; }
    }
}
