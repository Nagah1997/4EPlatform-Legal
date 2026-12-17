using _4EPlatform.Application.Features.StudyAiFeature.Command;

namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public interface IAiBackendClient
    {
        Task<BCoreSmartCallResult> PostMultipartAsync(
            string endpoint,
            BaseRequest request,
            Dictionary<string, string?>? extraFields = null,
            CancellationToken ct = default);

        Task<BCoreSmartCallResult> PostMultipartRawAsync(
            string endpoint,
            Dictionary<string, string?> fields,
            List<KeyValuePair<string, IFormFile>>? files = null,
            CancellationToken ct = default);
    }
}
