namespace RiskApi.Application.DTO
{
    public class AzureDevOpsConfigResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string AzureDevOpsId { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string PatEncrypted { get; set; } = "***stored securely***"; 
    }
}
