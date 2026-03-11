using System.Text.Json;
using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Infrastructure.Analyzers;

public class DomainAgeAnalyzer : IUrlAnalyzer
{
    private readonly IHttpClientFactory _httpClientFactory;

    public DomainAgeAnalyzer(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public string Name => "Domain Age";

    public async Task<AnalyzerResult> AnalyzeAsync(Uri url, CancellationToken cancellationToken = default)
    {
        var domain = url.Host.TrimStart("www.".ToCharArray());

        DateTime? registrationDate = await GetRegistrationDateAsync(domain, cancellationToken);

        if (registrationDate is null)
        {
            return new AnalyzerResult
            {
                AnalyzerName = Name,
                RiskLevel = RiskLevel.Suspicious,
                Score = 20,
                Reason = "Could not determine domain registration date"
            };
        }

        var ageInDays = (DateTime.UtcNow - registrationDate.Value).TotalDays;

        var (score, riskLevel, reason) = ageInDays switch
        {
            < 30  => (70, RiskLevel.Phishing,   $"Domain registered only {(int)ageInDays} day(s) ago — very high risk"),
            < 90  => (50, RiskLevel.Phishing,   $"Domain registered {(int)ageInDays} days ago — high risk"),
            < 180 => (35, RiskLevel.Suspicious, $"Domain registered {(int)ageInDays} days ago — moderately suspicious"),
            < 365 => (15, RiskLevel.Suspicious, $"Domain registered {(int)ageInDays} days ago — slightly suspicious"),
            _     => (0,  RiskLevel.Safe,        $"Domain registered {(int)(ageInDays / 365)} year(s) ago — looks established")
        };

        return new AnalyzerResult
        {
            AnalyzerName = Name,
            RiskLevel = riskLevel,
            Score = score,
            Reason = reason
        };
    }

    private async Task<DateTime?> GetRegistrationDateAsync(string domain, CancellationToken cancellationToken)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(
                $"https://rdap.org/domain/{domain}", cancellationToken);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("events", out var events))
                return null;

            foreach (var ev in events.EnumerateArray())
            {
                if (ev.TryGetProperty("eventAction", out var action) &&
                    action.GetString() == "registration" &&
                    ev.TryGetProperty("eventDate", out var date) &&
                    DateTime.TryParse(date.GetString(), out var parsed))
                {
                    return parsed.ToUniversalTime();
                }
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
