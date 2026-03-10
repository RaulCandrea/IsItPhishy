namespace PhishingDetector.Core.Models;

public class UrlAnalysisResult
{
    public required string Url { get; set; }
    public RiskLevel OverallRisk { get; set; }
    public int TotalScore { get; set; } // 0-100
    public List<AnalyzerResult> Breakdown { get; set; } = [];
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
}
