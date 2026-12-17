
using _4EPlatform.Application.IntegrationAuth;
using IdentityModel.Client;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace _4EPlatform.Application.Helpers
{

    public class TokenService : ITokenService
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IConfiguration _configuration;
        private readonly IIntegrationService _integrationService;
        public TokenService(IHttpContextAccessor contextAccessor, IConfiguration configuration, IIntegrationService integrationService)
        {
            _contextAccessor = contextAccessor;
            _configuration = configuration;
            _integrationService = integrationService;
        }

        public async Task<CallOptions> AcquireToken()
        {
            var httpContext = _contextAccessor?.HttpContext;

            var acceptLanguage = httpContext != null
                ? httpContext.Request.Headers["Accept-Language"].ToString()
                : BackgroundAuthContext.AcceptLanguage;

            string? jwtToken = httpContext != null
                ? httpContext.Request.Headers["Authorization"]
                : BackgroundAuthContext.Token;
            if (string.IsNullOrWhiteSpace(jwtToken))
            {
                return new CallOptions();
            }

            if (jwtToken.StartsWith("Bearer "))
            {
                jwtToken = jwtToken.Substring("Bearer ".Length);
            }
            var metadata = new Metadata
        {
           { "Authorization", $"Bearer {jwtToken}" },
           {  "Accept-Language", acceptLanguage ?? "en" }
        };
            var callOptions = new CallOptions(metadata);
            return await System.Threading.Tasks.Task.FromResult(callOptions);
        }

        public async Task<CallOptions> GetAccessTokenAsync()
        {
            //var client = new HttpClient();
            //var url = _configuration.GetSection("IdentityUrl").Get<string>();
            //var disco = await client.GetDiscoveryDocumentAsync(url);
            //var tokenResponse = await client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
            //{
            //    Address = $"{url}connect/token",
            //    ClientId = "AggregatorClient",
            //    ClientSecret = "secret",
            //    Scope = "CPAggregatorAPI"
            //});

            //if (tokenResponse.IsError)
            //{
            //    throw new Exception($"Error getting access token: {tokenResponse.Error}");
            //}

            //var jwtToken = tokenResponse.AccessToken;
            var jwtToken= await IntegrateAsync();
            if (string.IsNullOrEmpty(jwtToken))
            {
                throw new Exception($"Error getting access token");
            }
            var metadata = new Metadata
            {
                 { "Authorization", $"Bearer {jwtToken}" }
            };
            var callOptions = new CallOptions(metadata);
            return await Task.FromResult(callOptions);
        }

        public async Task<string?> IntegrateAsync(CancellationToken cancellationToken = default)
        {

          var response=  await _integrationService.IntegrateAsync(cancellationToken);

            return response?.Result;
        }


    }

   
}
