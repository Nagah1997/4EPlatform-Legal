namespace _4EPlatform.Application.Features.SessionReportFeature.Command.AddSessionReport
{
    public class AddSessionReportResponse
    {
        public SessionReportResponseDto SessionReportDto { get; set; } = null!;
    }

    public class SessionReportResponseDto
    {
        public Guid Id { get; set; }
    }
}
