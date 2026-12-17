using _4EPlatform.Application.Features.LookUps.CourtAreaFeature;
using _4EPlatform.Application.Features.LookUps.CourtAreas.Command.Update;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Insert;
using _4EPlatform.Application.Features.LookUps.CourtTypes.Command.Update;
using _4EPlatform.Application.Features.Masharakat.Query.GetCaseStagesForShare.Dtos;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using _4EPlatform.Domain.Models.LookUps;
using _4EPlatform.Domain.Models.SessionModels;

namespace _4EPlatform.Application.Mapping.ShareMapping
{
    public class ShareFeatureProfile : Profile
    {
        public ShareFeatureProfile()
        {
            // 1. Mapping for Attachments
            CreateMap<CaseStageAttachment, SharedAttachmentDto>();

            // 2. Mapping for NewsPapers
            CreateMap<CaseNewsPaper, SharedNewsPaperDto>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore());

            // 3. Mapping for Sessions
            CreateMap<CaseStageSession, SharedSessionDto>()
                .ForMember(dest => dest.CaseStageAttachments, opt => opt.MapFrom(src =>
                    src.CaseStageAttachments))
                .ForMember(dest => dest.CaseNewsPapers, opt => opt.MapFrom(src =>
                    src.CaseNewsPapers));

            // 4. Mapping for CaseStage
            CreateMap<CaseStage, SharedCaseStageDto>()
                .ForMember(dest => dest.CaseStageAttachments, opt => opt.MapFrom(src =>
                    src.CaseStageAttachments))
                .ForMember(dest => dest.CaseNewsPapers, opt => opt.MapFrom(src =>
                    src.CaseNewsPapers))
                .ForMember(dest => dest.CaseStageSessions, opt => opt.MapFrom(src =>
                    src.CaseStageSessions))
                .ForMember(dest => dest.PleadingStageNameAr, opt => opt.MapFrom(src =>
                    src.LKPleadingStage != null
                        ? src.LKPleadingStage.NameAr
                        : null))
                .ForMember(dest => dest.PleadingStageNameEn, opt => opt.MapFrom(src =>
                    src.LKPleadingStage != null
                        ? src.LKPleadingStage.NameEn
                        : null));
            //5 Mappinf For CourtArea
            CreateMap<InsertCourtAreaRequest, CourtArea>();
            CreateMap<UpdateCourtAreaRequest, CourtArea>();
            //5 Mappinf For CourtType
            CreateMap<InsertCourtTypeRequest, CourtType>();
            CreateMap<UpdateCourtTypeRequest, CourtType>();

        }
    }
}
