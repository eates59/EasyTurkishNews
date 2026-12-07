# Easy Turkish News - Quick Start Guide

## 🚀 Getting Started

### Prerequisites
- .NET 9.0 SDK (download from https://dotnet.microsoft.com/download)
- SQL Server LocalDB (included with Visual Studio)
- Visual Studio 2026 Community Edition (optional, can use VS Code)

### Step 1: Open the Project

**Using Visual Studio 2026:**
1. Open Visual Studio 2026
2. File → Open → Project/Solution
3. Navigate to `C:\Users\erdem\source\repos\EasyTurkishNews\EasyTurkishNews.sln`
4. Wait for NuGet packages to restore

**Using Command Line:**
```bash
cd C:\Users\erdem\source\repos\EasyTurkishNews
dotnet restore
```

### Step 2: Build the Solution

**Using Visual Studio:**
- Build → Build Solution (Ctrl+Shift+B)

**Using Command Line:**
```bash
cd C:\Users\erdem\source\repos\EasyTurkishNews
dotnet build EasyTurkishNews.sln
```

Expected output:
```
Build succeeded.
  0 Warning(s)
  0 Error(s)
```

### Step 3: Run the Application

**Using Visual Studio:**
1. Set `EasyTurkishNews.Web` as startup project (right-click → Set as Startup Project)
2. Press F5 to run with debugging
3. Browser opens to `http://localhost:5000`

**Using Command Line:**
```bash
cd C:\Users\erdem\source\repos\EasyTurkishNews\src\EasyTurkishNews.Web
dotnet run
```

Expected output:
```
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
	  Request starting HTTP/1.1 POST http://localhost:5000/
	  Now listening on: http://localhost:5000
	  Now listening on: https://localhost:5001
	  Application started. Press Ctrl+C to exit.
```

### Step 4: Access the Application

| Page | URL |
|------|-----|
| **Home (News Grid)** | http://localhost:5000 |
| **Filter by Category** | http://localhost:5000/?category=gundem |
| **Article Detail** | http://localhost:5000/haber/yapay-zeka-insan-hayatini-nasil-degistiriyor |
| **Admin Form** | http://localhost:5000/Admin/AddArticle |

---

## 🧪 Running Tests

**Using Visual Studio Test Explorer:**
1. Test → Windows → Test Explorer (Ctrl+E, T)
2. Click "Run All Tests" (green play icon)
3. Watch 40 tests pass in Test Explorer

**Using Command Line:**
```bash
cd C:\Users\erdem\source\repos\EasyTurkishNews
dotnet test tests/EasyTurkishNews.Tests/EasyTurkishNews.Tests.csproj
```

Expected output:
```
Test run completed. Ran 40 test(s). 40 Passed, 0 Failed
Time Elapsed: 323 ms
```

---

## 📝 Adding Your First Article

### Via Admin Form (Recommended)

1. Navigate to http://localhost:5000/Admin/AddArticle
2. Fill in the form:
   - **Makale Başlığı** (Title): e.g., "İklim Değişikliği Küresel Tehdit"
   - **Özet** (Summary): e.g., "Bilim insanları küresel ısınmanın etkilerini tartışıyor."
   - **Kategori** (Category): Select from dropdown (5 options)
   - **Kapak Resmi URL** (Image URL): Paste any image URL
   - **Kaynak** (Source): e.g., "BBC Türkçe"
   - **Makale İçeriği** (Paragraphs): Type paragraphs, each on a new line
3. Click "Yayınla" (Publish)
4. See success message
5. Return to home - your article appears!

### Form Validation

The form validates:
- **Client-side**: HTML5 + jQuery Validate (real-time feedback)
- **Server-side**: 
  - Required fields (title, summary, category, paragraphs)
  - Title ≤ 200 characters
  - Summary ≤ 500 characters
  - Duplicate slug prevention
  - Minimum 1 paragraph

---

## 🎨 Features to Explore

### Home Page Features
- **Category Filter**: Click buttons (Gündem, Dünya, Bilim & Teknoloji, Spor, Kültür)
- **Active Indicator**: Current category highlighted
- **Card Hover**: Shadow effect, slight zoom
- **Responsive Layout**: Resize browser to see 1→2→3 column grid
- **Dark Mode**: Automatic based on OS preference

### Article Detail Features
- **Gradient Header**: Purple background with article title
- **Category Badge**: Click to filter by that category
- **Summary Box**: Highlighted introduction
- **Typography**: Optimized for reading (720px max width)
- **Source Attribution**: Displays at bottom
- **Share Buttons**: Twitter, Facebook, LinkedIn, copy URL
- **Related Articles**: 3 articles from same category
- **Back Link**: Easy return to home

### Admin Form Features
- **Real-time Validation**: Red border on invalid fields
- **Character Counters**: Shows remaining characters
- **Category Dropdown**: 5 available categories
- **Paragraph Instructions**: Helper text with examples
- **Turkish Slugs**: Auto-generates from title (ç→c, etc.)
- **Read Time**: Auto-calculated from paragraphs
- **JSON Conversion**: Paragraphs saved as JSON array

---

## 🗄️ Database

### Connection String
Located in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EasyTurkishNewsDb;Trusted_Connection=true;"
}
```

### Auto-Seeding
On app startup, the database is auto-populated with:
- **5 Categories**: Gündem, Dünya, Bilim & Teknoloji, Spor, Kültür
- **3 Sample Articles**: Turkish news about AI, World Cup, Theater

### Database Schema
```sql
-- Categories table
CREATE TABLE Categories (
	Id INT PRIMARY KEY IDENTITY,
	Name NVARCHAR(100) NOT NULL,
	Slug NVARCHAR(100) NOT NULL UNIQUE,
	DisplayOrder INT
);

-- Articles table
CREATE TABLE Articles (
	Id INT PRIMARY KEY IDENTITY,
	CategoryId INT NOT NULL FOREIGN KEY REFERENCES Categories(Id),
	Title NVARCHAR(200) NOT NULL,
	Slug NVARCHAR(100) NOT NULL UNIQUE INDEX,
	Summary NVARCHAR(500),
	ContentJson NVARCHAR(MAX),
	ImageUrl NVARCHAR(500),
	Source NVARCHAR(200),
	ReadTimeMinutes INT,
	CreatedAt DATETIME DEFAULT GETUTCDATE(),
	PublishedAt DATETIME,
	IsPublished BIT DEFAULT 1
);
```

### Viewing Data (SQL Server Management Studio)

```sql
-- View all articles
SELECT * FROM Articles;

-- View articles by category
SELECT a.Title, c.Name, a.PublishedAt 
FROM Articles a 
JOIN Categories c ON a.CategoryId = c.Id 
ORDER BY a.PublishedAt DESC;

-- Count articles per category
SELECT c.Name, COUNT(a.Id) AS ArticleCount
FROM Categories c
LEFT JOIN Articles a ON c.Id = a.CategoryId
GROUP BY c.Name;
```

---

## 🐛 Troubleshooting

### "Cannot connect to database"
```bash
# Reset LocalDB
sqllocaldb stop mssqllocaldb
sqllocaldb start mssqllocaldb
dotnet run
```

### "Port 5000 already in use"
```bash
# Run on different port
dotnet run --urls="http://localhost:5100"
```

### "NuGet packages missing"
```bash
dotnet restore
dotnet build --no-restore
```

### Tests fail or compilation errors
```bash
# Clean and rebuild
dotnet clean
dotnet build
dotnet test
```

### HTTPS certificate warning
```bash
# Trust the development certificate
dotnet dev-certs https --trust
```

---

## 📚 Documentation

| Document | Purpose |
|----------|---------|
| **IMPLEMENTATION_COMPLETE.md** | Full system architecture & feature overview |
| **ADMIN_PAGE_DOCUMENTATION.md** | Detailed admin form guide for editors |
| **ADMIN_PAGE_QUICK_REFERENCE.md** | 1-page admin form quick start |
| **README.md** | Project overview & setup |

---

## 🎯 MVP Scope

### ✅ Implemented
- Simplified news articles (Turkish, plain language)
- 5 categories: Agenda, World, Science & Tech, Sports, Culture
- Responsive news grid: mobile 1-col, tablet 2-col, desktop 3-col
- Article detail page with optimized typography (720px, 18px+, 1.6 line-height)
- Admin form for fast article publishing
- SQL Server + EF Core database
- Dark mode support
- Turkish character handling (slugs)
- 40 unit tests (all passing)

### ❌ Future (Post-MVP)
- Audio / Podcast player
- Glossary / Vocabulary tooltips
- User authentication & comments
- Full-text search
- Bookmarks / favorites
- User preferences (font size, theme)

---

## 🚀 Deployment

### Local Development
```bash
dotnet run
# → http://localhost:5000
```

### Docker Deployment (optional)
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY bin/Release/net9.0/publish/ .
ENTRYPOINT ["dotnet", "EasyTurkishNews.Web.dll"]
```

### Azure App Service
1. `dotnet publish -c Release`
2. Upload `bin/Release/net9.0/publish/` to Azure
3. Configure connection string in app settings
4. Deploy and test

### SQL Server Requirements
- **Development**: SQL Server LocalDB (included with Visual Studio)
- **Production**: Azure SQL Database or on-premises SQL Server 2019+
- **Backups**: Enable automatic backups for safety

---

## 📞 Support

For issues or questions:
1. Check documentation files in project root
2. Review test files for usage examples
3. Inspect SQL Server data with SSMS
4. Enable debug logging in `appsettings.json`:
   ```json
   "Logging": {
	 "LogLevel": {
	   "Default": "Debug",
	   "Microsoft": "Information"
	 }
   }
   ```

---

## 🎉 You're Ready!

Your Easy Turkish News application is fully set up. Start by:
1. ✅ Running the application (`dotnet run`)
2. ✅ Viewing the home page (http://localhost:5000)
3. ✅ Adding an article via admin form
4. ✅ Reading an article
5. ✅ Running tests to verify everything works

**Happy coding! 🇹🇷**
