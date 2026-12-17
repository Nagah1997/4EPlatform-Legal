using _4EPlatform.Application.Features.Referral.DTO;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Mapping.AdditionalFilesMap
{
    public class AdditionalFilesMap : Profile
    {
        public AdditionalFilesMap()
        {
            CreateMap<AddAdditionalAttachmentDTO, AttachmentCase>()
                .ForMember(dest => dest.CaseId, opt => opt.MapFrom((src, dest, destMember, context) => (Guid)context.Items["CaseId"]))
                .ForMember(dest => dest.UrlType, opt => opt.MapFrom(_ => UrlType.Legal))

                .ForMember(dest => dest.CaseAttachmentType, opt => opt.MapFrom(_ => CaseAttachmentType.Normal))

                .ForMember(dest => dest.IsAttachmentMain, opt => opt.MapFrom(_ => false));
        }
    }
}
