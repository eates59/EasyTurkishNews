using EasyTurkishNews.Web.Data;
using EasyTurkishNews.Web.Helpers;
using EasyTurkishNews.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EasyTurkishNews.Web.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<Article> Articles { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string? SelectedCategory { get; set; }
    public string? SelectedCategoryName { get; set; }

    public async Task OnGetAsync(string? category = null)
    {
        // Load all categories
        Categories = await _context.Categories
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        // Load articles
        var query = _context.Articles
            .AsNoTracking()
            .Where(a => a.IsPublished)
            .OrderByDescending(a => a.PublishedAt);

        // Filter by category if provided
        if (!string.IsNullOrWhiteSpace(category))
        {
            var categorySlug = category.ToLower();
            var selectedCat = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Slug == categorySlug);

            if (selectedCat != null)
            {
                query = query.Where(a => a.CategoryId == selectedCat.Id).OrderByDescending(a => a.PublishedAt);
                SelectedCategory = categorySlug;
                SelectedCategoryName = selectedCat.Name;
            }
        }

        Articles = await query.ToListAsync();
    }

    public string GetCategoryUrl(string categorySlug)
    {
        return $"/?category={categorySlug}";
    }

    public string GetArticleUrl(Article article)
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
