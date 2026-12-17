namespace _4EPlatform.Application.IClientGrpc.Lookup
{
    public interface ILookupClient
    {
        public Task<List<ResponseGetLookUpSecertLevelById>> GetListOfSecretLevelAsync(List<string> Ids);
        public Task<List<ResponseGetLookUpById>> GetListLkAttachmentTypeAsync(List<string> Ids);

        public Task<Guid?> GetDefaultUser(DefaultUserType? orgType, TeamMemberType? teamMemberType);
        public Task<bool> CheckWeightLkSecret(string SubWeight, string MainWeight);
        public Task<List<ResponseGetLookUpSecertLevelById>> GetAllSecretLevelAsync();

        Task<bool> CheckLkAttachmentTypeIdsAreFound(List<string> LkAttachmentTypeIds);

        Task<bool> CheckLkSecretLevelIdsAreFound(List<string> LkSecretLevelIds);
      
        Task<ResponseGetAllLookUps> GetSecretLevelsAsync(List<string> secretLevelIds);
        Task<ResponseLookUpIdentityTypeList> GetIdentityTypeAsync();
    }
}
