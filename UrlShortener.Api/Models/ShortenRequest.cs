using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Models;

public class ShortenRequest
{
    [Required]
    [Url]
    public string Url { get; set; } = string.Empty;

    public string? CustomCode { get; set; }
}