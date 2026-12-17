using _4EPlatform.Application.Features.StudyAiFeature.Command;
using Azure;
using System.Data.Common;
using System.Net.Http.Headers;

namespace _4EPlatform.Application.Ingration.AI.Helper
{
    public class AiBackendClient : IAiBackendClient
    {
        private readonly HttpClient _http;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AiBackendClient> _logger;
        public AiBackendClient(HttpClient http,IHttpContextAccessor httpContextAccessor, ILogger<AiBackendClient> logger)
        {
            _http = http;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;

        }

        public async Task<BCoreSmartCallResult> PostMultipartAsync(
            string endpoint,
            BaseRequest request,
            Dictionary<string, string?>? extraFields = null,
            CancellationToken ct = default)
        {
            var fields = request.ToFields();
            if (extraFields is not null)
            {
                foreach (var (key, value) in extraFields)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        fields[NormalizeKey(key)] = value;
                }
            }

            var files = request.ToFiles();
            return await PostMultipartRawAsync(endpoint, fields, files, ct);
        }

        public async Task<BCoreSmartCallResult> PostMultipartRawAsync(
            string endpoint,
            Dictionary<string, string?> fields,
            List<KeyValuePair<string, IFormFile>>? files = null,
            CancellationToken ct = default)
        {
            var content = new MultipartFormDataContent();

            if (fields != null)
            {
                foreach (var (key, value) in fields)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        content.Add(new StringContent(value), NormalizeKey(key));
                }
            }

            if (files != null)
            {
                foreach (var (key, file) in files)
                {
                    if (file != null && file.Length > 0)
                        content.Add(CreateFileContent(file, key), NormalizeKey(key), file.FileName);
                }
            }

            var httpRequest = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = content
            };

            ForwardAuthorization(httpRequest);

            try
            {
                var response = await _http.SendAsync(httpRequest, ct);
                var body = await response.Content.ReadAsStringAsync(ct);

                return new BCoreSmartCallResult
                {
                    IsSuccess = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Content = body,
                    Error = response.IsSuccessStatusCode ? null : body
                };
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(ex, "Request to  AI Failed");

                return new BCoreSmartCallResult
                {
                    IsSuccess = false,
                    StatusCode = 504,
                    Error = ex.Message
                    //"SmartServiceTimeout"
                };


            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Request to  AI Failed");

                return new BCoreSmartCallResult
                {
                    IsSuccess = false,
                    StatusCode = 503,
                    Error = ex.Message
                };
            }

         
        }

        private static HttpContent CreateFileContent(IFormFile file, string? key = null)
        {
            var stream = file.OpenReadStream();
            var fileContent = new StreamContent(stream);

            fileContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType);

            var name = !string.IsNullOrWhiteSpace(key) ? NormalizeKey(key) : file.Name;
            fileContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = $"\"{name}\"",
                FileName = $"\"{file.FileName}\""
            };

            return fileContent;
        }

        /// <summary>إزالة المسافات الزائدة وتحويل لـ lowercase</summary>
        private static string NormalizeKey(string key) =>
            key?.Trim().ToLowerInvariant() ?? string.Empty;
        /// <summary>
        /// Passes the caller's Authorization header straight through to the smart service,
        /// the same way TokenService does for the gRPC clients.
        /// </summary>
        private  void ForwardAuthorization(HttpRequestMessage request)
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();

            if (string.IsNullOrWhiteSpace(token))
                return;

            if (!token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                token = $"Bearer {token}";

            request.Headers.TryAddWithoutValidation("Authorization", token);
        }
    }
}

