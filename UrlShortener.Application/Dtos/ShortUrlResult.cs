namespace UrlShortener.Application.Dtos;

public record ShortUrlResult(string Code, string LongUrl, int Visits, DateTime CreatedAtUtc);