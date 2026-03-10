using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class SslCertificateAnalyzer : IUrlAnalyzer
{
    public string Name => "SSL Certificate";

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
