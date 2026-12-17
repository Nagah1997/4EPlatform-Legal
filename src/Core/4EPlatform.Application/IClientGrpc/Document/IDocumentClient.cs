using _4EPlatform.Application.Proto.LegalDefense;
using CheckDeleteFileGrpc;

namespace _4EPlatform.Application.IClientGrpc.Document
{
    public interface IDocumentClient
    {
        Task<bool> ValidateDeleteFiles(CheckDeleteFilesRequest request);

    }
}
