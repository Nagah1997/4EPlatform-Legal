using _4EPlatform.Application.IClientGrpc.Document;
using CheckDeleteFileGrpc;

namespace _4EPlatform.Application.ClientGrpc.Document
{

    public class DocumentClient : IDocumentClient
    {
        private readonly ILogger<DocumentClient> _logger;

        private readonly CheckDeleteFiles.CheckDeleteFilesClient _filesClient;
        public DocumentClient(ILogger<DocumentClient> logger, CheckDeleteFiles.CheckDeleteFilesClient filesClient)
        {
            _logger = logger;
            _filesClient = filesClient;

        }
      
        public async Task<bool> CheckActionPermissionIdsAreFound(List<string> UserIds)
        {
            try
            {
                return true;

            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
        }
        public async Task<bool> ValidateDeleteFiles(CheckDeleteFilesRequest request)
        {    
            try
            {
                var response = await _filesClient.ValidateDeleteFilesAsync(request);

                bool isValid = response.Results.All(result => result.CanDelete);
                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while processing the request Message:{ex.Message}, StackTrace:{ex.StackTrace}");
                return false;

            }
        }
    }
}