namespace _4EPlatform.Application.Helpers
{
    public interface IValidateUserLevelSecret
    {
        public Task CheckSecretLevel(Guid CaseID);
    }
}
