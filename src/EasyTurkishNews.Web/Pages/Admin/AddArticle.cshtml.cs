using EasyTurkishNews.Web.Data;
using EasyTurkishNews.Web.Helpers;
using EasyTurkishNews.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EasyTurkishNews.Web.Pages.Admin;

public class AddArticleModel : PageModel
{
    private readonly AppDbContext _context;

    public AddArticleModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public AddArticleInputModel Input { get; set; } = new();

    public List<SelectListItem> Categories { get; set; } = new();

    public string? Message { get; set; }
    public string MessageType { get; set; } = string.Empty;

    public async Task OnGetAsync()
    {
        await LoadCategories();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return Page();
        }

        try
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(Input.Title))
            {
                ModelState.AddModelError("Input.Title", "Başlık alanı zorunludur.");
                await LoadCategories();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Input.Summary))
            {
                ModelState.AddModelError("Input.Summary", "Özet alanı zorunludur.");
                await LoadCategories();
                return Page();
            }

            if (Input.CategoryId <= 0)
            {
                ModelState.AddModelError("Input.CategoryId", "Lütfen bir kategori seçiniz.");
                await LoadCategories();
                return Page();
            }

            if (string.IsNullOrWhiteSpace(Input.ParagraphContent))
            {
                ModelState.AddModelError("Input.ParagraphContent", "İçerik alanı zorunludur.");
                await LoadCategories();
                return Page();
            }

            // Verify category exists
            var category = await _context.Categories.FindAsync(Input.CategoryId);
            if (category == null)
            {
                ModelState.AddModelError("Input.CategoryId", "Seçilen kategori bulunamadı.");
                await LoadCategories();
                return Page();
            }

            // Convert paragraphs to JSON using ContentHelper
            var contentJson = ContentHelper.ParagraphsToJson(Input.ParagraphContent);
            var paragraphs = ContentHelper.GetParagraphs(contentJson);

            if (paragraphs.Count == 0)
            {
                ModelState.AddModelError("Input.ParagraphContent", "Lütfen en az bir paragraf girin.");
                await LoadCategories();
                return Page();
            }

            // Calculate read time using ContentHelper
            var readTimeMinutes = ContentHelper.CalculateReadTimeMinutes(contentJson);

            // Generate slug from title using SlugHelper
            var slug = SlugHelper.GenerateSlug(Input.Title);

            // Check for duplicate slug
            var existingArticle = await _context.Articles
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Slug == slug);

            if (existingArticle != null)
            {
                ModelState.AddModelError("Input.Title", "Bu başlıktan benzeri bir makale zaten mevcut. Lütfen farklı bir başlık kullanınız.");
                await LoadCategories();
                return Page();
            }

            // Create article
            var article = new Article
            {
                Title = Input.Title.Trim(),
                Slug = slug,
                Summary = Input.Summary.Trim(),
                ContentJson = contentJson,
                ImageUrl = string.IsNullOrWhiteSpace(Input.ImageUrl) ? null : Input.ImageUrl.Trim(),
                Source = string.IsNullOrWhiteSpace(Input.Source) ? null : Input.Source.Trim(),
                ReadTimeMinutes = readTimeMinutes,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CategoryId = Input.CategoryId
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            Message = $"Makale '{Input.Title}' başarıyla yayınlandı!";
            MessageType = "success";

            // Clear form
            Input = new();
            await LoadCategories();
            return Page();
        }
        catch (Exception ex)
        {
            Message = $"Hata oluştu: {ex.Message}";
            MessageType = "error";
            await LoadCategories();
            return Page();
        }
    }

    private async Task LoadCategories()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        Categories = categories.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToList();

        Categories.Insert(0, new SelectListItem
        {
            Value = "",
            Text = "-- Kategori Seçiniz --"
        });
    }
}

public class AddArticleInputModel
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string? ImageUrl { get; set; }
    public string? Source { get; set; }
    public string ParagraphContent { get; set; } = string.Empty;
}
