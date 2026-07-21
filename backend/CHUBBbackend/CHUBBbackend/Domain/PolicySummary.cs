namespace CHUBBbackend.Domain;

public class PolicySummary
{
    public int TotalPolicies { get; set; }
    public Dictionary<string, int> CountsByStatus { get; set; } = new();
    public Dictionary<string, decimal> TotalPremiumByLineOfBusiness { get; set; } = new();
    public int ExpiringSoonCount { get; set; }
    public int ExpiringSoonWindowDays { get; set; }
}
