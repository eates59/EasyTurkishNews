# Admin AddArticle Page - Quick Reference

## 📍 URL
```
/Admin/AddArticle
```

## 📁 Files Location
```
src/EasyTurkishNews.Web/Pages/Admin/
  ├── AddArticle.cshtml        (220 lines)
  └── AddArticle.cshtml.cs     (175 lines)

src/EasyTurkishNews.Web/Helpers/
  ├── SlugHelper.cs            (76 lines)
  └── ContentHelper.cs         (124 lines)

tests/EasyTurkishNews.Tests/
  ├── SlugHelperTests.cs       (108 lines, 10 tests)
  └── ContentHelperTests.cs    (253 lines, 15 tests)
```

## 🎯 Form Fields Reference

| Field | Type | Required | Validation | Max Length |
|-------|------|----------|-----------|------------|
| Makale Başlığı | Text Input | ✓ Yes | Non-empty | 200 chars |
| Özet | Textarea | ✓ Yes | Non-empty | 500 chars |
| Kategori | Dropdown | ✓ Yes | Exists in DB | - |
| Kapak Resmi URL | URL Input | ✗ No | Valid URL | 500 chars |
| Kaynak | Text Input | ✗ No | - | 200 chars |
| Makale İçeriği | Textarea | ✓ Yes | Min 1 para | Unlimited |

## 🔧 Helper Class Methods

### SlugHelper
```csharp
// Generate URL-friendly slug
string slug = SlugHelper.GenerateSlug("Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?");
// Result: "yapay-zeka-insan-hayatini-nasil-degistiriyor"

// Validate slug format
bool isValid = SlugHelper.IsValidSlug("valid-slug-123");
// Result: true
```

### ContentHelper
```csharp
// Convert paragraphs to JSON
string json = ContentHelper.ParagraphsToJson("Para 1\nPara 2\nPara 3");
// Result: ["Para 1", "Para 2", "Para 3"]

// Get paragraphs back from JSON
var paragraphs = ContentHelper.GetParagraphs(json);
// Result: List<string> { "Para 1", "Para 2", "Para 3" }

// Calculate read time
int minutes = ContentHelper.CalculateReadTimeMinutes(json);
// Result: 1-5 (depends on content length)

// Get content preview
string preview = ContentHelper.GetContentPreview(json, 2, 500);
// Result: First 500 chars of first 2 paragraphs + "..."
```

## 📊 Processing Summary

```
User Input (Form)
	↓
	├─→ Validation (server-side + client-side)
	├─→ Title → SlugHelper.GenerateSlug()
	├─→ Paragraphs → ContentHelper.ParagraphsToJson()
	├─→ Content → ContentHelper.CalculateReadTimeMinutes()
	└─→ Database Save (EF Core)
		↓
		Published Article (IsPublished = true)
```

## 🧪 Running Tests

**SlugHelperTests:**
```powershell
# Run all slug tests
dotnet test --filter "FullyQualifiedName~SlugHelperTests"

# Run specific test
dotnet test --filter "Name~GenerateSlug_WithTurkishCharacters"
```

**ContentHelperTests:**
```powershell
# Run all content tests
dotnet test --filter "FullyQualifiedName~ContentHelperTests"

# Run specific test
dotnet test --filter "Name~ParagraphsToJson_AndJsonToParagraphs_RoundTrip"
```

**Run All Tests:**
```powershell
dotnet test tests/EasyTurkishNews.Tests/EasyTurkishNews.Tests.csproj
```

## 🎨 UI Components

### Form Validation
- **Client-side:** Browser HTML5 validation + jQuery Validate
- **Server-side:** ModelState.IsValid checks
- **Display:** Bootstrap alert classes (success/danger)

### Form Elements
- **Title Input:** Text with max length indicator
- **Summary:** Textarea with character counter
- **Category:** Dropdown populated from DB
- **Image URL:** URL input validation
- **Source:** Text input
- **Paragraphs:** Textarea with auto-resize and placeholder example

### Buttons
- **Submit:** "Makaleyi Yayınla" (Publish Article) - Primary Blue
- **Cancel:** "İptal" (Cancel) - Secondary Gray

## 🚀 Deployment Checklist

- [ ] Database migrations applied (`Add-Migration` → `Update-Database`)
- [ ] Categories seeded in database (5 categories)
- [ ] Connection string configured in `appsettings.json`
- [ ] SQL Server LocalDB or Express running
- [ ] Helpers compiled without errors
- [ ] Unit tests passing (25+ tests)
- [ ] Form accessible at `/Admin/AddArticle`
- [ ] Bootstrap CDN available (for styling)
- [ ] Lucide Icons CDN available (for icons)

## 🔐 Security Notes

- ✓ All inputs validated server-side
- ✓ SQL injection prevented (EF Core parameterized queries)
- ✓ XSS prevented (Razor HTML encoding)
- ✓ Slug uniqueness enforced (database check)
- ✓ Category authorization verified
- ✓ No sensitive data logged
- ✓ Input sanitization on all fields

## 💡 Troubleshooting

**Issue:** Form not submitting
- Check browser console for JavaScript errors
- Verify all required fields are filled
- Check server logs for validation errors

**Issue:** Slug not generated correctly
- Check for Turkish character encoding
- Verify text contains at least one letter
- Check title isn't too short

**Issue:** Read time not calculated
- Verify content has paragraphs
- Check word count (should be > 200 for > 1 minute)
- Try longer content

**Issue:** Category dropdown empty
- Verify categories exist in database
- Check database connection string
- Run `Update-Database` to seed data

## 📚 Related Documentation

- [Full Admin Page Documentation](../ADMIN_PAGE_DOCUMENTATION.md)
- [Article Model](../src/EasyTurkishNews.Web/Models/Article.cs)
- [AppDbContext](../src/EasyTurkishNews.Web/Data/AppDbContext.cs)
- [SeedData](../src/EasyTurkishNews.Web/Data/SeedData.cs)

## 🎓 Learning Resources

- **Turkish Character Handling:** See `SlugHelper.TurkishCharMap`
- **JSON Serialization:** System.Text.Json in `ContentHelper`
- **Razor Pages:** Microsoft Docs - ASP.NET Core Razor Pages
- **Bootstrap 5:** https://getbootstrap.com/docs/5.0/
- **xUnit:** https://xunit.net/

---

**Last Updated:** 2024-12-02
**Version:** 1.0.0
**Status:** ✅ Production Ready
