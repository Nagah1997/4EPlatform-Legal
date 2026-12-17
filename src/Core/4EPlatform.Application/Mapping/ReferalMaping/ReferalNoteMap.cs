using _4EPlatform.Application.Features.Referral.DTO;

namespace _4EPlatform.Application.Mapping.ReferalMaping
{
    public class ReferalNoteMap : Profile
    {
        public ReferalNoteMap()
        {
            CreateMap<AddReferralNoteDTO, CaseReferral>()
            .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.CaseId, opt => opt.MapFrom((src, dest, destMember, context) => (Guid)context.Items["CaseId"]))
            .ForMember(dest => dest.MemberAction, opt => opt.MapFrom(_ => MemberAction.Referral));

        }
    }
}
