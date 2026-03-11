using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Services;

public class PhishingDetectionService : IPhishingDetectionService
{
    private readonly IEnumerable<IUrlAnalyzer> _analyzers;

    public PhishingDetectionService(IEnumerable<IUrlAnalyzer> analyzers)
    {
        _analyzers = analyzers;
    }

    public async Task<UrlAnalysisResult> AnalyzeAsync(string url, CancellationToken cancellationToken = default)
    {
        var uri = new Uri(url);

        var tasks = _analyzers.Select(a => a.AnalyzeAsync(uri, cancellationToken));
        var results = await Task.WhenAll(tasks);

        var totalScore = Math.Min(results.Sum(r => r.Score), 100);

        var overallRisk = totalScore switch
        {
            >= 60 => RiskLevel.Phishing,
            >= 25 => RiskLevel.Suspicious,
            _     => RiskLevel.Safe
        };

        return new UrlAnalysisResult
        {
            Url = url,
            OverallRisk = overallRisk,
            TotalScore = totalScore,
            Breakdown = [.. results]
        };
    }
}
