using PhishingDetector.Core.Models;

namespace PhishingDetector.Core.Interfaces;

public interface IUrlAnalyzer
{
    string Name { get; }
    Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default);
}
