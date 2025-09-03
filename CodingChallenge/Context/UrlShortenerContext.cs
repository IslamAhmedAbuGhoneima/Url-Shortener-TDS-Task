using CodingChallenge.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace CodingChallenge.Context;

public class UrlShortenerContext : DbContext
{
    public UrlShortenerContext(DbContextOptions<UrlShortenerContext> options)
        : base(options)
    { }

    public DbSet<UrlVisit> UrlVisits { get; set; }

    public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortenedUrl>(entity =>
        {
            entity.HasIndex(e => e.ShortCode).IsUnique();
            entity.Property(e => e.OriginalUrl).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.ShortCode).IsRequired().HasMaxLength(10);
        });

        modelBuilder.Entity<UrlVisit>(entity =>
        {
            entity.HasOne(v => v.ShortenedUrl)
                  .WithMany(u => u.Visits)
                  .HasForeignKey(v => v.ShortenedUrlId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
