using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Application.Features.SessionReportFeature.Query.GetAllAttachementBySessionReportId
{
    public class GetAllAttachementBySessionReportIdRequest 
    {
        public Guid SessionReportId { get; set; }

    }
}
