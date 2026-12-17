using _4EPlatform.Application.Features.CaseStageFeaure.Query.GetCaseStageByCaseId.Dtos;
using _4EPlatform.Application.Features.SessionReportFeature.Query.GetSessionReportById.Dtos;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId
{
    public class GetAllAttachementBySessionReportIdResponse
    {
        public List<GetAllAttachementBySessionReportIdDto> Dto { get; set; }
    }
}
