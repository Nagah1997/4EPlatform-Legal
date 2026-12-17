using _4EPlatform.Application.Features.CaseNewspaperFeature.DTO.NewsPaper;
using _4EPlatform.Domain.Models.CaseNewsPaperModels;
using CaseNewsPaperFieldOptin = _4EPlatform.Domain.Models.CaseNewsPaperModels.CaseNewsPaperFieldOptin;

namespace _4EPlatform.Application.Mapping.NewsPaperMapping
{
    public class NewsPaperResponseMapping : Profile
    {
        public NewsPaperResponseMapping()
        {
            CreateMap<CaseNewsPaper, GetNewsPaperDtoResponse>()
                .ForMember(dest => dest.NewsPaperTemplateContent,
                    opt => opt.MapFrom(src => src.Description))
                .ForMember(dest => dest.PaperReplies,
                    opt => opt.MapFrom(src => src.ReplyNewsPaperReplies
                        .Select(x => x.ReplyCaseNewsPaper)
                        .Select(x => x.Name)
                        .ToList()))
                .ForMember(dest => dest.CaseNewsPaperAttachmentsDto,
                    opt => opt.MapFrom(src => src.CaseNewsPaperAttachments));

            CreateMap<CaseNewsPaperAttachment, CaseNewsPaperAttachmentDto>();

            CreateMap<CaseNewsPaperDepartment, CaseNewsPaperDepartmentDto>()
                .ForMember(dest => dest.CaseNewsPaperDepartmentID,
                    opt => opt.MapFrom(src => src.Id));

            CreateMap<CaseNewsPaperField, CaseNewsPaperFieldDto>()
                .ForMember(dest => dest.CaseNewsPaperFieldID,
                    opt => opt.MapFrom(src => src.Id));

            CreateMap<CaseNewsPaperFieldOptin, CaseNewsPaperFieldOptinDto>();
        }
    }
}
