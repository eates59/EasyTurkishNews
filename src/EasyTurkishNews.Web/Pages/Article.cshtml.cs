using EasyTurkishNews.Web.Data;
using EasyTurkishNews.Web.Helpers;
using EasyTurkishNews.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EasyTurkishNews.Web.Pages;

public class ArticleModel : PageModel
{
    private readonly AppDbContext _context;

    public ArticleModel(AppDbContext context)
    {
        _context = context;
    }

    public Article? Article { get; set; }
    public List<string> Paragraphs { get; set; } = new();
    public List<Article> RelatedArticles { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        // Load article by slug
        Article = await _context.Articles
            .AsNoTracking()
            .Include(a => a.Category)
            .FirstOrDefaultAsync(a => a.Slug == slug && a.IsPublished);

        if (Article == null)
        {
            return NotFound();
        }

        // Extract paragraphs from JSON
        Paragraphs = ContentHelper.GetParagraphs(Article.ContentJson);

        // Load related articles from same category
        if (Article.Category != null)
        {
            RelatedArticles = await _context.Articles
                .AsNoTracking()
                .Where(a => a.CategoryId == Article.CategoryId && a.Id != Article.Id && a.IsPublished)
                .OrderByDescending(a => a.PublishedAt)
                .Take(3)
                .ToListAsync();
        }

        // Set page title
        ViewData["Title"] = $"{Article.Title} - Easy Turkish News";

        return Page();
    }

    public string GetCategoryUrl()
    {
        if (Article?.Category != null)
        {
            return $"/?category={Article.Category.Slug}";
        }
        return "/";
    }

    public string GetRelatedArticleUrl(Article article)
    {
        return $"/haber/{article.Slug}";
    }

    public string GetArticlePreview(Article article, int maxLength = 150)
    {
        return ContentHelper.GetContentPreview(article.ContentJson, 1, maxLength);
    }

    public int GetParagraphCount(Article article)
    {
        return ContentHelper.GetParagraphCount(article.ContentJson);
    }
}
