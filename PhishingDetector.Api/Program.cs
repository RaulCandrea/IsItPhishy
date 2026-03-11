using PhishingDetector.Core.Interfaces;
using PhishingDetector.Infrastructure.Analyzers;
using PhishingDetector.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Analyzers
builder.Services.AddScoped<IUrlAnalyzer, UrlPatternAnalyzer>();
builder.Services.AddScoped<IUrlAnalyzer, SslCertificateAnalyzer>();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IUrlAnalyzer, DomainAgeAnalyzer>();
builder.Services.AddScoped<IUrlAnalyzer, DomainReputationAnalyzer>();
builder.Services.AddScoped<IUrlAnalyzer, BlacklistAnalyzer>();

// Orchestrator
builder.Services.AddScoped<IPhishingDetectionService, PhishingDetectionService>();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
