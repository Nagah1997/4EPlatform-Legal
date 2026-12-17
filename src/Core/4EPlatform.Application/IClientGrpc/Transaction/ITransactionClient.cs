using _4EPlatform.Application.Protos.TransactionCaseProto;


namespace _4EPlatform.Application.IClientGrpc.Transaction
{
    public interface ITransactionClient
    {
        Task<bool> CheckTransactionIdsAreFound(List<string> TransactionIds);
        Task<GetTransactionRelatedResponse?> GetTransactionRelatedSafeAsync(Guid caseId, int reference);
        Task<GetTransactionByTransactionIDResponse> GetTransactionData(string TransactionId);
    }
}
