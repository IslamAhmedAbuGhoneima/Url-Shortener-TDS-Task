using CodingChallenge.Context;
using CodingChallenge.Dto;
using CodingChallenge.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace CodingChallenge.Service;

public class UrlService(UrlShortenerContext context,
    IHttpContextAccessor httpContext) : IUrlService
{
    private const string BaseUrl = "https://smi.to/";
    private const string Characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";


    public async Task<string?> GetOriginalUrlAsync(string shortCode)
    {
        var url = 
            (await context.ShortenedUrls.FirstOrDefaultAsync(url => url.ShortCode == shortCode))?.OriginalUrl;

        return url;
    }

    public async Task RecordVisitAsync(string originalUrl)
    {
        var shortenedUrl =
            await context.ShortenedUrls.FirstOrDefaultAsync(url => url.OriginalUrl == originalUrl);

        if (shortenedUrl is null)
            throw new Exception("We can not mark this url as visited because we can't find it");

        var urlVisit = new UrlVisit
        {
            IpAddress = httpContext.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            ShortenedUrlId = shortenedUrl.Id,
        };

        await context.UrlVisits.AddAsync(urlVisit);

        await context.SaveChangesAsync();
    }

    public async Task<ShortenUrlResponse> ShortenUrlAsync(string originalUrl)
    {
        var existingUrl =
            await context.ShortenedUrls.FirstOrDefaultAsync(url => url.OriginalUrl == originalUrl);

        if(existingUrl is not null)
        {
            return new ShortenUrlResponse
            {
                OriginalUrl = existingUrl.OriginalUrl,
                ShortCode = existingUrl.ShortCode,
                CreatedAt = existingUrl.CreatedAt,
                ShortUrl = $"{BaseUrl}{existingUrl.ShortCode}"
            };
        }

        string shortCode;
        do
        {
            shortCode = GenerateUniqueShortCode();
        } while (await context.ShortenedUrls.AnyAsync(url => url.ShortCode == shortCode));

        var url = new ShortenedUrl
        {
            OriginalUrl = originalUrl,
            ShortCode = shortCode,
        };

        await context.ShortenedUrls.AddAsync(url);
        await context.SaveChangesAsync();

        var response = new ShortenUrlResponse
        {
            OriginalUrl = url.OriginalUrl,
            ShortCode = url.ShortCode,
            ShortUrl = $"{BaseUrl}{shortCode}",
            CreatedAt = url.CreatedAt,
        };
        return response;
    }

    public async Task<UrlStatsResponse?> UrlStatsAsync(string shortCode)
    {
        var url = await context.ShortenedUrls
            .Include(u => u.Visits)
            .FirstOrDefaultAsync(url => url.ShortCode == shortCode);

        if (url == null)
            return null;

        return new UrlStatsResponse
        {
            OriginalUrl = url.OriginalUrl,
            ShortCode = url.ShortCode,
            ShortUrl = $"{BaseUrl}{url.ShortCode}",
            TotalVisits = url.Visits.Count(),
            CreatedAt = url.CreatedAt,
            LastVisited = url.Visits.Any() ? url.Visits.Max(v => v.VisitedAt) : null,
        };
    }

    private string GenerateUniqueShortCode(int length = 6)
    {
        var shortCode = new StringBuilder("");
        var random = new Random();

        for (int i = 0; i < length; i++)
        {
            shortCode.Append(Characters[random.Next(Characters.Length)]);
        }

        return shortCode.ToString();
    }
}
