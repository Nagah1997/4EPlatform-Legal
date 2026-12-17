using System.Text.Json.Serialization;

namespace _4EPlatform.Application.IntegrationAuth
{
    public class IntegrationRequest
    {
        [JsonPropertyName("userName")]
        public string UserName { get; set; } = string.Empty;
    }
}
