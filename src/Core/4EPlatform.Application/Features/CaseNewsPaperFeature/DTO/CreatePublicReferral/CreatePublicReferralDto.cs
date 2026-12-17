namespace _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreatePublicReferral
{
    public class CreatePublicReferralDto
    {
        public Guid NewsPaperId { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string Comment { get; set; }
        public List<Guid>? UserIds { get; set; }

    }
}
