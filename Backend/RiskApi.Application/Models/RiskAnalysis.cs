namespace RiskApi.Application.Models
{
    public class RiskAnalysis
    {
        public required string RiskName { get; set; }
        public required List<RiskTask> Tasks { get; set; }
         public required string AzureDevOpsId { get; set; }
    }
}