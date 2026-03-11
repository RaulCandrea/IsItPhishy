using Microsoft.AspNetCore.Mvc;
using PhishingDetector.Core.Interfaces;
using PhishingDetector.Core.Models;

namespace PhishingDetector.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UrlController : ControllerBase
{
    private readonly IPhishingDetectionService _detectionService;

    public UrlController(IPhishingDetectionService detectionService)
    {
        _detectionService = detectionService;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<UrlAnalysisResult>> Analyze(
        [FromBody] UrlAnalysisRequest request,
        CancellationToken cancellationToken)
    {
        if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
            return BadRequest("Invalid URL format.");

        var result = await _detectionService.AnalyzeAsync(request.Url, cancellationToken);
        return Ok(result);
    }
}
