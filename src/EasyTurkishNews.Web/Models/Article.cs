namespace EasyTurkishNews.Web.Models;

public class Article
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Summary { get; set; } = string.Empty;

    public string ContentJson { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? Source { get; set; }

    public int ReadTimeMinutes { get; set; }

    public bool IsPublished { get; set; }

    public DateTime PublishedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key
    public int CategoryId { get; set; }

    // Navigation property
    public Category? Category { get; set; }
}
