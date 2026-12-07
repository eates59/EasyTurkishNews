using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasyTurkishNews.Web.Data;
using EasyTurkishNews.Web.Helpers;

namespace EasyTurkishNews.Web.Controllers.Api.v1;

/// <summary>
/// RESTful API controller for managing articles.
/// Provides endpoints for article listing, detail retrieval, and article creation.
/// </summary>
[ApiController]
[Route("api/v1/articles")]
public class ArticlesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ArticlesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET: api/v1/articles?category={slug}
    /// Returns a list of published articles, optionally filtered by category.
    /// Projects to ArticleListDto to prevent over-posting and circular JSON references.
    /// </summary>
    /// <param name="category">Optional category slug to filter articles</param>
    /// <returns>List of ArticleListDto</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArticleListDto>>> GetArticles(string? category)
    {
        // Base query: only published articles, ordered by newest first
        var query = _context.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt);

        // Apply category filter if provided
        if (!string.IsNullOrWhiteSpace(category))
        {
            var categorySlug = category.ToLower();
            query = query.Where(a => a.Category.Slug == categorySlug).OrderByDescending(a => a.PublishedAt);
        }

        // Project to DTO
        var articles = await query.Select(a => new ArticleListDto
        {
            Id = a.Id,
            Title = a.Title,
            Slug = a.Slug,
            Summary = a.Summary,
            CategoryName = a.Category != null ? a.Category.Name : "Bilinmeyen",
            ImageUrl = a.ImageUrl,
            PublishedAt = a.PublishedAt,
            ReadTimeMinutes = a.ReadTimeMinutes
        }).ToListAsync();

        return Ok(articles);
    }

    /// <summary>
    /// GET: api/v1/articles/{slug}
    /// Returns complete article details by slug, including parsed content paragraphs.
    /// Returns 404 Not Found if the article does not exist.
    /// </summary>
    /// <param name="slug">The article slug</param>
    /// <returns>ArticleDetailDto or 404</returns>
    [HttpGet("{slug}")]
    public async Task<ActionResult<ArticleDetailDto>> GetArticle(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return BadRequest("Slug cannot be empty");
        }

        // Load article by slug
        var article = await _context.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);

        if (article == null)
        {
            return NotFound($"Article with slug '{slug}' not found");
        }

        // Use helper to parse paragraphs from JSON (static method call)
        var paragraphs = ContentHelper.GetParagraphs(article.ContentJson);

        // Project to Detail DTO
        var dto = new ArticleDetailDto
        {
            Id = article.Id,
            Title = article.Title,
            Slug = article.Slug,
            Summary = article.Summary,
            ContentJson = article.ContentJson, // Keep original JSON for editing
            SourceAttribution = article.Source,
            CategoryName = article.Category?.Name ?? "Bilinmeyen",
            ImageUrl = article.ImageUrl,
            PublishedAt = article.PublishedAt,
            ReadTimeMinutes = article.ReadTimeMinutes,
            Paragraphs = paragraphs
        };

        return Ok(dto);
    }

    /// <summary>
    /// POST: api/v1/articles
    /// Accepts CreateArticleDto, generates slug, converts paragraphs to JSON, saves to database.
    /// Returns 201 Created via CreatedAtAction.
    /// </summary>
    /// <param name="dto">CreateArticleDto with article data</param>
    /// <returns>201 Created result</returns>
    [HttpPost]
    public async Task<ActionResult> CreateArticle([FromBody] CreateArticleDto dto)
    {
        if (dto == null)
        {
            return BadRequest("Article data is required");
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return BadRequest("Title is required");
        }

        if (string.IsNullOrWhiteSpace(dto.Summary))
        {
            return BadRequest("Summary is required");
        }

        if (dto.CategoryId <= 0)
        {
            return BadRequest("Category is required");
        }

        // Verify category exists
        var categoryExists = await _context.Categories
            .AsNoTracking()
            .AnyAsync(c => c.Id == dto.CategoryId);

        if (!categoryExists)
        {
            return BadRequest($"Category with ID {dto.CategoryId} does not exist");
        }

        // Use helper to generate URL slug using Turkish-aware logic (static method call)
        var generatedSlug = SlugHelper.GenerateSlug(dto.Title);

        // Check for duplicate slug
        var slugExists = await _context.Articles
            .AsNoTracking()
            .AnyAsync(a => a.Slug == generatedSlug);

        if (slugExists)
        {
            // Append a number to make it unique
            var baseSlug = generatedSlug;
            var counter = 1;
            while (await _context.Articles
                .AsNoTracking()
                .AnyAsync(a => a.Slug == $"{baseSlug}-{counter}"))
            {
                counter++;
            }
            generatedSlug = $"{baseSlug}-{counter}";
        }

        // Use helper to convert line-separated paragraph text to JSON array (static method call)
        var contentJson = ContentHelper.ParagraphsToJson(dto.RawContent);

        // Calculate read time
        var readTime = ContentHelper.CalculateReadTimeMinutes(contentJson);

        // Create the article entity
        var article = new EasyTurkishNews.Web.Models.Article
        {
            Title = dto.Title,
            Summary = dto.Summary,
            Slug = generatedSlug,
            ContentJson = contentJson,
            CategoryId = dto.CategoryId,
            ImageUrl = dto.ImageUrl,
            Source = dto.SourceAttribution,
            ReadTimeMinutes = readTime,
            PublishedAt = DateTime.UtcNow,
            IsPublished = true,
            CreatedAt = DateTime.UtcNow
        };

        // Save to database
        _context.Articles.Add(article);
        await _context.SaveChangesAsync();

        // Return 201 Created
        return CreatedAtAction(
            nameof(GetArticle),
            new { slug = article.Slug },
            new { message = "Makale başarıyla yayınlandı", articleId = article.Id }
        );
    }
}

/// <summary>
/// DTO for listing articles in the API response.
/// Prevents over-posting and circular JSON references.
/// </summary>
public class ArticleListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime PublishedAt { get; set; }
    public int ReadTimeMinutes { get; set; }
}

/// <summary>
/// DTO for detailed article information returned by the API.
/// Includes parsed content paragraphs and full article metadata.
/// </summary>
public class ArticleDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ContentJson { get; set; } = string.Empty; // Original JSON for editing
    public string SourceAttribution { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime PublishedAt { get; set; }
    public int ReadTimeMinutes { get; set; }
    public List<string> Paragraphs { get; set; } = new(); // Parsed paragraphs
}

/// <summary>
/// DTO for creating a new article via the API.
/// Contains only the input fields needed for article creation.
/// </summary>
public class CreateArticleDto
{
    /// <summary>
    /// The article title (required, max 200 characters)
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The article summary/abstract (required, max 500 characters)
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("summary")]
    public string Summary { get; set; } = string.Empty;

    /// <summary>
    /// Raw paragraph content, line-separated (required)
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("rawContent")]
    public string RawContent { get; set; } = string.Empty;

    /// <summary>
    /// Category ID (required, must exist in Categories table)
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("categoryId")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Optional cover image URL
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("imageUrl")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Optional source attribution
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("sourceAttribution")]
    public string? SourceAttribution { get; set; }
}

/// <summary>
/// DTO for category information returned by the API.
/// </summary>
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}