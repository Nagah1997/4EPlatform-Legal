using _4EPlatform.Application.Features.GetAllTemplateByOrgForLegal;
using _4EPlatform.Application.Protos.TemplateProtos;

namespace _4EPlatform.Application.Services.TemplateServices
{
    public class TemplateService : TemplateProtoForLegalService.TemplateProtoForLegalServiceBase
    {
        private readonly IMediator _mediator;

        public TemplateService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async override Task<ResponseGetAllTemplateByOrgForLegal> GetAllTemplateByOrgForLegal(RequestGetAllTemplateByOrgForLegal request, ServerCallContext context)
        {

            var requestDtos = request.TemplateRequest.Select(x => new GetAllTemplateByOrgForLegalRequest
            {
                TemplateId = Guid.TryParse(x.TemplateId, out Guid templateId) ? templateId : default(Guid),

                CaseNewsPaperType = (CaseNewsPaperType)x.TemplateType,
            }).ToList();

            var query = new GetAllTemplateByOrgForLegalQuery(requestDtos);

            var result = await _mediator.Send(query);
            if (!result.IsSuccess)
            {
                return new ResponseGetAllTemplateByOrgForLegal
                {
                    IsSuccess = false,
                    Message = result.Value.Message,
                };
            }
            var response = new ResponseGetAllTemplateByOrgForLegal
            {
                IsSuccess = true,
                Message = "Retrieved Successfully",
            };
            response.TemplatesData.AddRange(result.Value.Dtos.Select(x => new ResponseGetAllTemplateByOrgForLegalProto
            {
                TemplateId = x.TemplatId.ToString(),
                RelatedCount = x.RelatedCount,
            }));

            return response;
        }

    }
}

