namespace RiskApi.Application.DTO
{
    public class AzureDevOpsConfigDto
    {
        public string AzureDevOpsId { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        public string Project { get; set; } = string.Empty;
        public string Pat { get; set; } = string.Empty; // Raw PAT input only
    }
}
