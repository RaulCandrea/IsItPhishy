namespace PhishingDetector.Core.Models;

public class AnalyzerResult
{
    public required string AnalyzerName { get; set; }
    public RiskLevel RiskLevel { get; set; }
    public required string Reason { get; set; }
    public int Score { get; set; } // 0-100
}
