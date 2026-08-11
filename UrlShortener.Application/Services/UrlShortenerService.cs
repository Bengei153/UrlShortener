using UrlShortener.Application.Dtos;
using UrlShortener.Application.Interfaces;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Services;

namespace UrlShortener.Application.Services;

public class UrlShortenerService
{
    private readonly IShortUrlRepository _repository;
    private const int MaxRetries = 5;

    public UrlShortenerService(IShortUrlRepository repository)
    {
        _repository = repository;
    }

    public async Task<ShortUrlResult> ShortenAsync(string longUrl, string? customCode = null)
    {
        // Reuse an existing short code if this long URL was already shortened.
        var existing = await _repository.GetByLongUrlAsync(longUrl);
        if (existing is not null)
        {
            return ToResult(existing);
        }

        ShortUrl shortUrl;

        if (!string.IsNullOrWhiteSpace(customCode))
        {
            if (await _repository.CodeExistsAsync(customCode))
                throw new InvalidOperationException("That custom code is already taken.");

            shortUrl = ShortUrl.CreateWithCode(customCode, longUrl);
        }
        else
        {
            shortUrl = await CreateWithUniqueCodeAsync(longUrl);
        }

        await _repository.AddAsync(shortUrl);
        await _repository.SaveChangesAsync();

        return ToResult(shortUrl);
    }

    public async Task<ShortUrlResult?> ResolveAsync(string code)
    {
        var shortUrl = await _repository.GetByCodeAsync(code);
        if (shortUrl is null) return null;

        shortUrl.RegisterVisit();
        await _repository.SaveChangesAsync();

        return ToResult(shortUrl);
    }

    private async Task<ShortUrl> CreateWithUniqueCodeAsync(string longUrl)
    {
        for (var attempt = 0; attempt < MaxRetries; attempt++)
        {
            var candidate = ShortUrl.Create(longUrl);
            if (!await _repository.CodeExistsAsync(candidate.Code))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException("Could not generate a unique short code. Try again.");
    }

    private static ShortUrlResult ToResult(ShortUrl s) =>
        new(s.Code, s.LongUrl, s.Visits, s.CreatedAtUtc);
}