namespace CodingChallenge.Models;

public class UrlVisit
{
    public int Id { get; set; }

    public string? IpAddress {  get; set; }

    public DateTime VisitedAt { get; set; } = DateTime.UtcNow;

    public int ShortenedUrlId { get; set; }

    public ShortenedUrl ShortenedUrl { get; set; } = null!;
}
