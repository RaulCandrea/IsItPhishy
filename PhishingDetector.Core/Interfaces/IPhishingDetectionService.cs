using PhishingDetector.Core.Models;

namespace PhishingDetector.Core.Interfaces;

public interface IPhishingDetectionService
{
    Task<UrlAnalysisResult> AnalyzeAsync(string url, CancellationToken cancellationToken = default);
}
