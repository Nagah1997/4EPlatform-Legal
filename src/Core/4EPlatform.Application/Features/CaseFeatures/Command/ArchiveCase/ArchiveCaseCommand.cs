using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.CaseFeatures.Command.ArchiveCase
{
    public class ArchiveCaseCommand : IRequest<Result<ArchiveCaseResponse>>
    {
        public ArchiveCaseRequest Request { get; set; }

        public ArchiveCaseCommand(ArchiveCaseRequest request)
        {
            Request = request;
        }
    }
}
