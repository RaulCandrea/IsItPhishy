using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class DomainReputationAnalyzer : IUrlAnalyzer
{
    public string Name => "Domain Reputation";

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
