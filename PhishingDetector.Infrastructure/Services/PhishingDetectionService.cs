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
        throw new NotImplementedException();
    }
}
