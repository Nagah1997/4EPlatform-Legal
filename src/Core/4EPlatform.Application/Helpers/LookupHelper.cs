namespace _4EPlatform.Application.Helpers
{
    public static class LookupHelper
    {
        public static ResponseGetLookUpSecertLevelById? GetSecretLevel(
            string secretLevelId,
            IEnumerable<ResponseGetLookUpSecertLevelById>? secretLevels)
        {
            if (string.IsNullOrEmpty(secretLevelId) || secretLevels == null)
                return null;

            return secretLevels.FirstOrDefault(x =>
                x.Id.Equals(secretLevelId, StringComparison.OrdinalIgnoreCase));
        }
    }
}