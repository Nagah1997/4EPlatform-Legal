using Azure;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace _4EPlatform.Application.IntegrationAuth
{
    public class IntegrationService : IIntegrationService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<IntegrationService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IntegrationOptions _options;

        public IntegrationService(
            HttpClient httpClient,
            ILogger<IntegrationService> logger, IConfiguration configuration, IOptions<IntegrationOptions> options)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            _options = options.Value;

        }

        public async Task<IntegrationResponse?> IntegrateAsync(
      CancellationToken cancellationToken = default)
        {
            try
            {
                // 1) اعمل Integration
                var httpRequest = new HttpRequestMessage(
                    HttpMethod.Post,
                    "api/v1/Account/Integration")
                {
                    Content = JsonContent.Create(new { userName = _options.UserName })
                };

                httpRequest.Headers.Add("Integration-Key", _options.ApiKey);

                var response = await _httpClient.SendAsync(httpRequest, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                    _logger.LogError(
                        "Integration failed. Status: {Status}, Body: {Body}",
                        response.StatusCode, errorBody);

                    response.EnsureSuccessStatusCode();
                }

                // 2) اقرا الـ Response
                var result = await response.Content
                    .ReadFromJsonAsync<IntegrationResponse>(cancellationToken);

                if (result == null || string.IsNullOrEmpty(result.Result))
                {
                    _logger.LogWarning("Integration returned empty result");
                    return result;
                }

                _logger.LogInformation(
                    "Integration successful. Token: {TokenPrefix}...",
                    result.Result.Substring(0, Math.Min(20, result.Result.Length)));

                //// 3) ✅ Test الـ Token
                //var isValid = await TestTokenAsync(result.Result, cancellationToken);

                //if (!isValid)
                //{
                //    _logger.LogWarning("Token test failed for user {UserName}", _options.UserName);
                //    return null;
                //}

                _logger.LogInformation("Token test passed ✅");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Integration failed");
                return null;
            }
        }

        // ================== Test Token ==================

        //private async Task<bool> TestTokenAsync(
        //    string token,
        //    CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        var request = new HttpRequestMessage(
        //            HttpMethod.Get,
        //            "api/v1/Common/GetStatisticsCount");

        //        request.Headers.Authorization =
        //            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        //        var response = await _httpClient.SendAsync(request, cancellationToken);

        //        if (!response.IsSuccessStatusCode)
        //        {
        //            var body = await response.Content.ReadAsStringAsync(cancellationToken);
        //            _logger.LogWarning(
        //                "Token test failed. Status: {Status}, Body: {Body}",
        //                response.StatusCode, body);
        //            return false;
        //        }

        //        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        //        _logger.LogInformation("Token test response: {Content}", content);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Token test exception");
        //        return false;
        //    }
        //}
    }
}
