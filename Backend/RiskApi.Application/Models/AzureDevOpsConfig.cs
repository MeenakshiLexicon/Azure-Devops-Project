using Newtonsoft.Json;

namespace RiskApi.Application.Models
{
    public class AzureDevOpsConfig
    {
        [JsonProperty("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string AzureDevOpsId { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string PatEncrypted { get; set; } = string.Empty;
    }
}
