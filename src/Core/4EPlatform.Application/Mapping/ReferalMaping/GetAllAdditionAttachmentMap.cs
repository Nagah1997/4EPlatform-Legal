using _4EPlatform.Application.Features.Referral.DTO;
using _4EPlatform.Domain.Models.CaseModels;

namespace _4EPlatform.Application.Mapping.ReferalMaping
{
    public class GetAllAdditionAttachmentMap : Profile
    {
        public GetAllAdditionAttachmentMap()
        {
            CreateMap<AttachmentCase, GetAllAdditionAttachmentDTO>();
        }


    }
}
