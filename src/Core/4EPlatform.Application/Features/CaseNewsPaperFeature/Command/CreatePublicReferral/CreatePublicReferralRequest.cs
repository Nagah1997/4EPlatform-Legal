using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.CreatePublicReferral;

namespace _4EPlatform.Application.Features.CaseNewspaperFeature.Command.CreatePublicReferral
{
    public class CreatePublicReferralRequest
    {
        public CreatePublicReferralDto Dto { get; set; }

        public CreatePublicReferralRequest(CreatePublicReferralDto dto)
        {
            Dto = dto;
        }

    }
}
