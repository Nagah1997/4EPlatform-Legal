

namespace _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update
{
    public class UpdateCourtTypeRequest
    {
        [PreventInjection(allowNewLines: true)]
        public string NameAr { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string NameEn { get; set; }
        public Guid? LKCaseDirectionId { get; set; }

    }
}
