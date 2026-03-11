using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;
using System.Text.RegularExpressions;

namespace PhishingDetector.Infrastructure.Analyzers;

public class UrlPatternAnalyzer : IUrlAnalyzer
{
    public string Name => "URL Pattern";

    private static readonly char[] SuspiciousChars = ['@', '%', '~', '!', '*', '\'', '(', ')'];

    private static readonly Regex NonAsciiInHost = new(@"[^\x20-\x7E]", RegexOptions.Compiled);

    private static readonly Regex ExcessiveSubdomains = new(@"^(?:[^.]+\.){4,}", RegexOptions.Compiled);

    private static readonly Regex IpAddressHost = new(
        @"^(\d{1,3}\.){3}\d{1,3}$", RegexOptions.Compiled);

    private static readonly Regex PercentEncodedHost = new(@"%[0-9A-Fa-f]{2}", RegexOptions.Compiled);

    public Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        var score = 0;
        var reasons = new List<string>();

        var fullUrl = url.AbsoluteUri;
        var host = url.Host;

        if (NonAsciiInHost.IsMatch(host))
        {
            score += 40;
            reasons.Add("Non-ASCII characters in host (possible homoglyph attack)");
        }

        if (fullUrl.Contains('@'))
        {
            score += 35;
            reasons.Add("'@' character found — may be used to obscure the real host");
        }

        if (IpAddressHost.IsMatch(host))
        {
            score += 30;
            reasons.Add("IP address used as host instead of domain name");
        }

        if (ExcessiveSubdomains.IsMatch(host))
        {
            score += 25;
            reasons.Add("Excessive subdomains — common in phishing to mimic legitimate domains");
        }

        if (PercentEncodedHost.IsMatch(host))
        {
            score += 25;
            reasons.Add("Percent-encoded characters in host — used to evade filters");
        }

        var suspiciousCharCount = fullUrl.Count(c => SuspiciousChars.Contains(c));
        if (suspiciousCharCount >= 3)
        {
            score += 20;
            reasons.Add($"High number of suspicious characters ({suspiciousCharCount}) in URL");
        }

        var dotCount = host.Count(c => c == '.');
        if (dotCount >= 4)
        {
            score += 15;
            reasons.Add($"Unusually high number of dots in host ({dotCount})");
        }

        if (url.AbsolutePath.Contains("//"))
        {
            score += 10;
            reasons.Add("Double slashes in URL path");
        }

        score = Math.Min(score, 100);

        var riskLevel = score switch
        {
            >= 60 => RiskLevel.Phishing,
            >= 25 => RiskLevel.Suspicious,
            _     => RiskLevel.Safe
        };

        var reason = reasons.Count > 0
            ? string.Join("; ", reasons)
            : "No unusual characters or patterns detected";

        return Task.FromResult(new AnalyzerResult
        {
            AnalyzerName = Name,
            RiskLevel = riskLevel,
            Score = score,
            Reason = reason
        });
    }
}
