namespace _4EPlatform.Application.Features.LookUps.CourtAreaFeature
{
    public record InsertCourtAreaRequest
    {
        [PreventInjection(allowNewLines: true)]
        public required string NameAr { get; set; }
        [PreventInjection(allowNewLines: true)]
        public required string NameEn { get; set; }
        public Guid? LKCourtTypeId { get; set; }
    }
}
