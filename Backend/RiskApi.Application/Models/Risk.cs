using Newtonsoft.Json;

namespace RiskApi.Application.Models
{
    public class Risk
    {
       
        [JsonProperty("id")]
        public string? Id { get; set; }

   
        [JsonProperty("documentName")]
        public required string DocumentName { get; set; }

    
         [JsonProperty("fields")]
        public Dictionary<string, object?> Fields { get; set; } = new();
    }
}
