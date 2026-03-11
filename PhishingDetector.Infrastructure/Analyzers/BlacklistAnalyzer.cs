using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class BlacklistAnalyzer : IUrlAnalyzer
{
    public string Name => "Blacklist";

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new AnalyzerResult
        {
            AnalyzerName = Name,
            RiskLevel = RiskLevel.Safe,
            Score = 0,
            Reason = "Not implemented yet"
        });
    }
}
