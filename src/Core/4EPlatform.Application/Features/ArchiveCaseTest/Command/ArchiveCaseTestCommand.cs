using _4EPlatform.Application.Features.ArchiveNewsPaperTest.Command;

namespace _4EPlatform.Application.Features.ArchiveNewsPaper.Command
{
    public class ArchiveCaseTestCommand : IRequest<Result<ArchiveCaseTestResponse>>
    {
        public ArchiveCaseTestCommand(ArchiveCaseTestRequest request)
        {
            Request = request;
        }

        public ArchiveCaseTestRequest Request { get; set; }
    }
}
