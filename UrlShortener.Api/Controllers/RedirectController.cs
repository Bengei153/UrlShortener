using Microsoft.AspNetCore.Mvc;
using UrlShortener.Application.Services;

namespace UrlShortener.Api.Controllers
{
    [ApiController]
    public class RedirectController : ControllerBase
    {
        private readonly UrlShortenerService _service;

        public RedirectController(UrlShortenerService service)
        {
            _service = service;
        }

        [HttpGet("/{code}")]
        public async Task<IActionResult> RedirectToLongUrl(string code)
        {
            var result = await _service.ResolveAsync(code);
            if (result is null) return NotFound(new { error = "Short URL not found." });

            return Redirect(result.LongUrl);
        }
    }
}
