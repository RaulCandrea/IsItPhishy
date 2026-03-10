using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class UrlPatternAnalyzer : IUrlAnalyzer
{
    public string Name => "URL Pattern";

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
