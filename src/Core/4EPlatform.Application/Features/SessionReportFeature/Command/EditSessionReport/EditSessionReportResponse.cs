namespace _4EPlatform.Application.Features.SessionReportFeature.Command.EditSessionReport
{
    public class EditSessionReportResponse
    {
        public SessionReportResponseDto SessionReportDto { get; set; } = null!;
    }

    public class SessionReportResponseDto
    {
        public Guid Id { get; set; }
    }
}
