namespace RiskApi.Configurations
{
    public class AzureDevOpsSettings
    {
        public required string Organization { get; set; }
        public required string Project { get; set; }
        public required string PAT { get; set; }
    }
}
