using UrlShortener.Domain.Entities;

namespace UrlShortener.Application.Interfaces;

public interface IShortUrlRepository
{
    Task<ShortUrl?> GetByCodeAsync(string code);
    Task<ShortUrl?> GetByLongUrlAsync(string longUrl);
    Task AddAsync(ShortUrl shortUrl);
    Task<bool> CodeExistsAsync(string code);
    Task SaveChangesAsync();
}