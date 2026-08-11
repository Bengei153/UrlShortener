using UrlShortener.Domain.Services;

namespace UrlShortener.Domain.Entities;

public class ShortUrl
{
    public int Id { get; private set; }
    public string Code { get; private set; }
    public string LongUrl { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public int Visits { get; private set; }

    private ShortUrl() { }

    private ShortUrl(string code, string longUrl)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Code cannot be empty.", nameof(code));

        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("Long URL must be a valid absolute http/https URL.", nameof(longUrl));

        Code = code;
        LongUrl = longUrl;
        CreatedAtUtc = DateTime.UtcNow;
        Visits = 0;
    }

    // Domain-generated code — the default path.
    public static ShortUrl Create(string longUrl)
    {
        return new ShortUrl(ShortCodeGenerator.Generate(), longUrl);
    }

    // Explicit code — used for custom aliases and for retrying after a collision.
    public static ShortUrl CreateWithCode(string code, string longUrl)
    {
        return new ShortUrl(code, longUrl);
    }

    public void RegisterVisit()
    {
        Visits++;
    }
}