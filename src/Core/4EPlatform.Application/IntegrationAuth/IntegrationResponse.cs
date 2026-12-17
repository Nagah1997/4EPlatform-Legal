using System.Text.Json.Serialization;

namespace _4EPlatform.Application.IntegrationAuth
{
    public class IntegrationResponse
    {
        [JsonPropertyName("result")]
        public string? Result { get; set; }        // JWT Token

        [JsonPropertyName("pageIndex")]
        public int PageIndex { get; set; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("totalItems")]
        public int TotalItems { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; }

        [JsonPropertyName("statusEnum")]
        public int StatusEnum { get; set; }
    }
}
