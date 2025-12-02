namespace RiskApi.Configurations
{
    public class CosmosDbSettings
    {
        public required string ConnectionString { get; set; }
        public required string DatabaseName { get; set; }
        public required Containers Containers { get; set; }
    }

    public class Containers
    {
        public required string RiskContainer { get; set; }
        public required string AzureDevOpsContainer { get; set; }
    }
}
