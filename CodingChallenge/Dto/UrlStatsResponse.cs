namespace CodingChallenge.Dto;

public class UrlStatsResponse
{
    public string OriginalUrl { get; set; } = string.Empty;

    public string ShortUrl { get; set; } = string.Empty;

    public string ShortCode { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public int TotalVisits { get; set; }

    public DateTime? LastVisited { get; set; }
}
