using Microsoft.EntityFrameworkCore;
using UrlShortener.Application.Interfaces;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence;

public class ShortUrlRepository : IShortUrlRepository
{
    private readonly AppDbContext _context;

    public ShortUrlRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<ShortUrl?> GetByCodeAsync(string code) =>
        _context.ShortUrls.FirstOrDefaultAsync(s => s.Code == code);

    public Task<ShortUrl?> GetByLongUrlAsync(string longUrl) =>
        _context.ShortUrls.FirstOrDefaultAsync(s => s.LongUrl == longUrl);

    public Task AddAsync(ShortUrl shortUrl) =>
        _context.ShortUrls.AddAsync(shortUrl).AsTask();

    public Task<bool> CodeExistsAsync(string code) =>
        _context.ShortUrls.AnyAsync(s => s.Code == code);

    public Task SaveChangesAsync() =>
        _context.SaveChangesAsync();
}