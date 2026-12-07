using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EasyTurkishNews.Web.Data;

namespace EasyTurkishNews.Web.Controllers.Api.v1;

/// <summary>
/// RESTful API controller for managing news categories.
/// Provides endpoint to retrieve all categories ordered by display order.
/// </summary>
[ApiController]
[Route("api/v1/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET: api/v1/categories
    /// Returns all categories ordered by DisplayOrder.
    /// Projects to CategoryDto to prevent over-posting and circular JSON references.
    /// </summary>
    /// <returns>List of CategoryDto</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                DisplayOrder = c.DisplayOrder
            })
            .ToListAsync();

        return Ok(categories);
    }
}