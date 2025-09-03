using CodingChallenge.Dto;

namespace CodingChallenge.Service;

public interface IUrlService
{
    Task<ShortenUrlResponse> ShortenUrlAsync(string originalUrl);
    Task<string?> GetOriginalUrlAsync(string shortCode);
    Task RecordVisitAsync(string originalUrl);
    Task<UrlStatsResponse?> UrlStatsAsync(string shortCode);
}
