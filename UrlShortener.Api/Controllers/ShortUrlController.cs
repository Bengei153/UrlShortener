using Microsoft.AspNetCore.Mvc;
using UrlShortener.Api.Models;
using UrlShortener.Application.Services;

namespace UrlShortener.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShortUrlController : ControllerBase
{
    private readonly UrlShortenerService _service;
    private readonly IConfiguration _configuration;

    public ShortUrlController(UrlShortenerService service, IConfiguration configuration)
    {
        _service = service;
        _configuration = configuration;
    }

    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] ShortenRequest request)
    {
        try
        {
            var result = await _service.ShortenAsync(request.Url, request.CustomCode);
            var baseUrl = _configuration["BaseUrl"] ?? $"{Request.Scheme}://{Request.Host}";

            return StatusCode(StatusCodes.Status201Created, new
            {
                shortCode = result.Code,
                shortUrl = $"{baseUrl}/{result.Code}",
                longUrl = result.LongUrl
            });
        }
        catch (InvalidOperationException ex)
        {
            // Custom code already taken, or retry budget exhausted
            return Conflict(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            // Domain validation failure (bad URL, empty code, etc.)
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{code}")]
    public async Task<IActionResult> GetInfo(string code)
    {
        var result = await _service.ResolveAsync(code);
        if (result is null) return NotFound(new { error = "Short code not found." });

        return Ok(new
        {
            shortCode = result.Code,
            longUrl = result.LongUrl,
            visits = result.Visits,
            createdAt = result.CreatedAtUtc
        });
    }
}