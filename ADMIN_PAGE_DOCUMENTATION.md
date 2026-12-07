# Admin AddArticle Page Implementation

## Overview

The Admin AddArticle page (`/Admin/AddArticle`) is a Razor Page form designed for fast article publishing. It includes form validation, automatic slug generation, paragraph-to-JSON conversion, and read-time calculation.

## File Structure

```
Pages/Admin/
├── AddArticle.cshtml          # Razor Page view
└── AddArticle.cshtml.cs       # Page model with form handling logic

Helpers/
├── SlugHelper.cs              # URL-friendly slug generation
└── ContentHelper.cs           # Content serialization utilities

Pages/
├── _Layout.cshtml             # Master layout template
├── _ViewImports.cshtml        # Global imports and namespaces
└── Shared/
	└── _ValidationScriptsPartial.cshtml  # Client-side validation
```

## Form Fields

### Required Fields
1. **Makale Başlığı (Title)** - Article title (max 200 chars)
2. **Özet / Başlık Altı (Summary)** - 1-2 sentence summary (max 500 chars)
3. **Kategori (Category)** - Dropdown selection of 5 categories
4. **Makale İçeriği (Paragraph Content)** - Line-separated paragraphs

### Optional Fields
1. **Kapak Resmi URL (Image URL)** - Full URL to cover image
2. **Kaynak / Atıf (Source)** - Attribution source (e.g., Anadolu Ajansı)

## Form Processing Flow

### 1. Validation
- Server-side validation for all required fields
- Category existence check
- Duplicate slug prevention
- Minimum 1 paragraph requirement

### 2. Paragraph Processing
- Line-separated paragraphs are split on `\r\n`, `\r`, or `\n`
- Empty lines are removed
- Whitespace is trimmed
- Paragraphs are serialized to JSON array string

```csharp
// Input:
First paragraph
Second paragraph
Third paragraph

// Output (ContentJson):
["First paragraph", "Second paragraph", "Third paragraph"]
```

### 3. Slug Generation
- Turkish special characters converted to ASCII (ç→c, ğ→g, etc.)
- Converted to lowercase
- Spaces replaced with hyphens
- Invalid characters removed
- Multiple hyphens consolidated
- Truncated to 100 characters max

```csharp
// Input: "Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?"
// Output: "yapay-zeka-insan-hayatini-nasil-degistiriyor"
```

### 4. Read Time Calculation
- Word count estimation: ~200 words per minute
- Minimum 1 minute
- Calculated from all paragraphs combined

### 5. Database Storage
- Article created with:
  - `IsPublished = true`
  - `PublishedAt = DateTime.UtcNow`
  - `CreatedAt = DateTime.UtcNow`
  - `UpdatedAt = DateTime.UtcNow`
- Immediately visible on home page

## Helper Classes

### SlugHelper
Utility class for generating URL-friendly slugs from Turkish text.

**Key Methods:**
- `GenerateSlug(string text)` - Converts text to URL-safe slug
- `IsValidSlug(string slug)` - Validates slug format
- `ReplaceTurkishCharacters(string text)` - Handles Turkish special characters

**Turkish Character Mapping:**
- ç → c, Ç → c
- ğ → g, Ğ → g
- ı → i, İ → i
- ö → o, Ö → o
- ş → s, Ş → s
- ü → u, Ü → u

### ContentHelper
Utility class for handling article content serialization and deserialization.

**Key Methods:**
- `ParagraphsToJson(string text)` - Converts line-separated paragraphs to JSON
- `JsonToParagraphs(string json)` - Converts JSON back to line-separated text
- `GetParagraphs(string json)` - Deserializes to List<string>
- `CalculateReadTimeMinutes(string json)` - Estimates read time
- `GetParagraphCount(string json)` - Gets paragraph count
- `GetContentPreview(string json)` - Gets truncated preview

## User Interface Features

### Form Features
- Bootstrap 5 responsive design
- Lucide Icons integration
- Real-time textarea auto-resize
- Client-side validation feedback
- Form validation error display
- Success/error message alerts
- Helpful info box with tips

### Mobile Responsive
- Responsive grid layout
- Mobile-optimized form fields
- Touch-friendly buttons
- Readable on all screen sizes

### Accessibility
- Semantic HTML
- Proper label associations
- ARIA attributes
- Required field indicators
- Clear error messages in Turkish

## Page Model Properties

### Input Binding
```csharp
[BindProperty]
public AddArticleInputModel Input { get; set; }

public class AddArticleInputModel
{
	public string Title { get; set; }
	public string Summary { get; set; }
	public int CategoryId { get; set; }
	public string? ImageUrl { get; set; }
	public string? Source { get; set; }
	public string ParagraphContent { get; set; }
}
```

### PageModel Properties
- `Categories` - Dropdown options
- `Message` - Success/error message
- `MessageType` - Alert type (success/error)

## Usage Example

**URL:** `https://localhost:5001/Admin/AddArticle`

### Form Input
```
Başlık: Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?
Özet: Yapay zeka teknolojisi her gün hayatımızın bir parçası haline geliyor.
Kategori: Bilim & Teknoloji
Kapak Resmi: https://example.com/ai.jpg
Kaynak: Anadolu Ajansı
İçerik:
Yapay zeka bugün çok önemli bir teknoloji haline geldi.
İnsanlar bu teknolojiyi günlük hayatlarında sık sık kullanıyorlar.
Hastanelerde doktor yardımcılarına yardımcı oluyor.
```

### Resulting Article Entity
```json
{
  "id": 1,
  "title": "Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?",
  "slug": "yapay-zeka-insan-hayatini-nasil-degistiriyor",
  "summary": "Yapay zeka teknolojisi her gün hayatımızın bir parçası haline geliyor.",
  "contentJson": "[\"Yapay zeka bugün çok önemli bir teknoloji haline geldi.\", \"İnsanlar bu teknolojiyi günlük hayatlarında sık sık kullanıyorlar.\", \"Hastanelerde doktor yardımcılarına yardımcı oluyor.\"]",
  "imageUrl": "https://example.com/ai.jpg",
  "source": "Anadolu Ajansı",
  "readTimeMinutes": 1,
  "isPublished": true,
  "publishedAt": "2024-12-02T12:00:00Z",
  "categoryId": 3,
  "createdAt": "2024-12-02T12:00:00Z",
  "updatedAt": "2024-12-02T12:00:00Z"
}
```

## Unit Tests

### SlugHelperTests
- Turkish character handling
- Special character removal
- Whitespace normalization
- Hyphen consolidation
- Length truncation
- Null/empty input handling
- Slug validation

### ContentHelperTests
- Paragraph to JSON conversion
- Empty line removal
- Whitespace trimming
- Read time calculation
- Paragraph counting
- Preview generation
- Round-trip conversion
- Error handling

## Styling & Responsive Design

### Breakpoints
- **Mobile:** < 768px (1 column)
- **Tablet:** 768px - 1024px (2 columns)
- **Desktop:** > 1024px (3 columns)

### Color Scheme
- Primary: #0d6efd (Blue)
- Success: #198754 (Green)
- Danger: #dc3545 (Red)
- Info: #0dcaf0 (Cyan)

### Dark Mode Support
- Uses `prefers-color-scheme: dark` media query
- Automatic theme detection
- Smooth color transitions

## Security Considerations

1. **Input Validation** - Server-side validation on all fields
2. **SQL Injection Prevention** - EF Core parameterized queries
3. **XSS Prevention** - HTML encoding in Razor templates
4. **Slug Uniqueness** - Database check prevents duplicates
5. **Category Authorization** - Verifies category exists before saving

## Performance

- Efficient EF Core queries with AsNoTracking()
- Single database round-trip for category load
- Minimal string operations (regex compilations cached)
- Automatic read time calculation (no external API calls)
- JSON serialization with System.Text.Json (high performance)

## Future Enhancements

1. **Image Upload** - Replace URL with file upload
2. **User Authentication** - Restrict to admin users
3. **Rich Text Editor** - Replace textarea with WYSIWYG editor
4. **Article Preview** - Preview before publishing
5. **Scheduled Publishing** - Publish at future time
6. **Article Versioning** - Track article changes
7. **Batch Article Import** - Upload multiple articles
8. **SEO Optimization** - Custom meta descriptions

## Troubleshooting

### Form Not Submitting
- Check browser console for JavaScript errors
- Verify all required fields are filled
- Check server logs for validation errors

### Slug Generation Issues
- Verify text contains at least one valid character
- Check for very long titles (> 100 chars)
- Ensure Turkish characters are properly encoded

### JSON Serialization Errors
- Verify paragraphs are properly separated
- Check for null/empty content
- Ensure no circular references in content

## See Also
- [SlugHelper](../Helpers/SlugHelper.cs)
- [ContentHelper](../Helpers/ContentHelper.cs)
- [Article Model](../Models/Article.cs)
- [AppDbContext](../Data/AppDbContext.cs)
