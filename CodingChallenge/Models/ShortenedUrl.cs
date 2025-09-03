namespace CodingChallenge.Models;

public class ShortenedUrl
{
    public int Id { get; set; }

    public string OriginalUrl { get; set; } = null!;

    public string ShortCode { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UrlVisit> Visits { get; set; } = [];
    
}
