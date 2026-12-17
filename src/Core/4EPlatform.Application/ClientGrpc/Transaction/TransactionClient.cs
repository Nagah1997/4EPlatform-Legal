

using _4EPlatform.Application.IClientGrpc.Transaction;
using _4EPlatform.Application.Protos.TransactionCaseProto;

namespace _4EPlatform.Application.ClientGrpc.Transaction
{
    public class TransactionClient(TransactionCaseProtoService.TransactionCaseProtoServiceClient _client) : ITransactionClient
    {
        public async Task<bool> CheckTransactionIdsAreFound(List<string> TransactionIds)
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }
        }



        public async Task<GetTransactionRelatedResponse?> GetTransactionRelatedSafeAsync(Guid caseId, int reference)
        {
            try
            {
                var request = new GetTransactionRelatedRequest
                {
                    ReferenceId = caseId.ToString(),
                    Reference = reference
                };

                var response = await _client.GetTransactionRelatedAsync(request);

                return response;
            }
            catch (Exception)
            {
                // هنا ممكن تعملي logging لو حابه
                return null; // 🔥 مهم جدًا عشان ميكسرش ال flow
            }
        }

        public async Task<GetTransactionByTransactionIDResponse> GetTransactionData(string _TransactionId)
        {
            try
            {
                var req = new GetTransactionByTransactionIDRequest { TransactionID = _TransactionId.ToString().ToLower() };

                var res = await _client.GetTransactionByTransactionIDAsync(req);
                return res;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While GRPC Call {ex.Message}");
                return null;
            }
        }

    }
}
