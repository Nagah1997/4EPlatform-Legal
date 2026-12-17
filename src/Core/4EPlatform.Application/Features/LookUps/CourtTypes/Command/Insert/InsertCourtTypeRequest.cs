

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Insert
{
    public class InsertCourtTypeRequest
    {
        [PreventInjection(allowNewLines: true)]
        public required string NameAr { get; set; }
        [PreventInjection(allowNewLines: true)]
        public required string NameEn { get; set; }
        public Guid? LKCaseDirectionId { get; set; } 

    }
}
