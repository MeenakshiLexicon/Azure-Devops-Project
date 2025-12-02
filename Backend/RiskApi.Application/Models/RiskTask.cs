namespace RiskApi.Application.Models
{
    public class RiskTask
    {
        public required string Action { get; set; }
        public required string Severity { get; set; }
        public required string Date { get; set; }
        public required string AssignedTo { get; set; }
    }
}