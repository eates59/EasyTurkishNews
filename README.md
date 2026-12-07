# Easy Turkish News (Türkçe Kolay Haberler)

A digital news platform designed to deliver complex global, political, economic, scientific, and cultural news in simple, clear, and easily understandable Turkish.

ℹ️ Demo Notice: This project was developed as a technical demonstration built in Microsoft Visual Studio 2026 Community Edition using GitHub Copilot powered by Claude 3.5 / 4.5 Haiku.

## Features

- 📰 **Simplified News Content** - Short, active-voice articles in plain Turkish
- 🏷️ **Category Filtering** - 5 categories: Agenda, World, Science & Tech, Sports, Culture
- 📱 **Responsive Design** - Mobile, tablet, and desktop viewports
- 🌐 **RESTful API** - JSON service endpoints
- 📖 **Distraction-Free Reading** - Optimized typography and layout
- 🌙 **Theme Support** - Dark/light theme toggle

## Tech Stack

- **Framework**: ASP.NET Core 9.0
- **Frontend**: Razor Pages, HTML5, CSS3
- **Database**: Microsoft SQL Server (EF Core)
- **Testing**: xUnit
- **IDE**: Microsoft Visual Studio 2026 Community Edition with GitHub Copilot (Claude 3.5 / 4.5 Haiku model integration)

## Prerequisites

- Microsoft Visual Studio 2026 Community Edition (with ASP.NET workload)
- .NET 9.0 SDK or higher
- Microsoft SQL Server LocalDB or Express

## Project Structure

```
EasyTurkishNews/
├── src/EasyTurkishNews.Web/
│   ├── Controllers/        # REST API endpoints
│   ├── Data/              # AppDbContext & SeedData
│   ├── Helpers/           # SlugHelper, ContentHelper
│   ├── Models/            # Category, Article entities
│   ├── Pages/             # Razor Pages views
│   ├── Program.cs         # DI & pipeline setup
│   └── appsettings.json   # Configuration
└── tests/EasyTurkishNews.Tests/  # Unit tests
```

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/EasyTurkishNews.git
   cd EasyTurkishNews
   ```

2. **Open in Visual Studio 2026**
   - Open `EasyTurkishNews.sln`

3. **Configure Database**
   - Update connection string in `appsettings.json` if needed
   - EF Core will automatically create and seed the database on first run

4. **Run the Application**
   - Press `F5` or click the Run button

## User Stories

- **US-01**: Browse news list on home page with responsive grid
- **US-02**: Filter news by category
- **US-03**: Focused article reading view (720px container, optimal typography)
- **US-04**: Fast article publishing for editors

## License

This project is licensed under the MIT License.

## Contributing

Contributions are welcome! Please follow clean architecture principles and include tests for new features.
