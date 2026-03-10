using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class DomainAgeAnalyzer : IUrlAnalyzer
{
    public string Name => "Domain Age";

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
