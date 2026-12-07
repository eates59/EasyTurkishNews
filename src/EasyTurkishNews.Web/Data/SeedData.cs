using EasyTurkishNews.Web.Models;
using System.Text.Json;

namespace EasyTurkishNews.Web.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        // Check if data already exists
        if (context.Categories.Any() && context.Articles.Any())
        {
            return;
        }

        // Create categories
        var categories = new List<Category>
        {
            new Category
            {
                Name = "Gündem",
                Slug = "gundem",
                Description = "Türkiye ve dünya gündeminden haberler",
                DisplayOrder = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Category
            {
                Name = "Dünya",
                Slug = "dunya",
                Description = "Uluslararası haberler",
                DisplayOrder = 2,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Category
            {
                Name = "Bilim & Teknoloji",
                Slug = "bilim-teknoloji",
                Description = "Bilim ve teknoloji haberlerim",
                DisplayOrder = 3,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Category
            {
                Name = "Spor",
                Slug = "spor",
                Description = "Spor haberlerim",
                DisplayOrder = 4,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Category
            {
                Name = "Kültür",
                Slug = "kultur",
                Description = "Kültür ve sanat haberlerim",
                DisplayOrder = 5,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        context.Categories.AddRange(categories);
        context.SaveChanges();

        // Create sample articles
        var articles = new List<Article>
        {
            new Article
            {
                Title = "Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?",
                Slug = "yapay-zeka-insan-hayatini-nasil-degistiriyor",
                Summary = "Yapay zeka teknolojisi her gün hayatımızın bir parçası haline geliyor. Telefonlardan işletmelere kadar birçok yerde kullanılıyor.",
                ContentJson = JsonSerializer.Serialize(new[]
                {
                    "Yapay zeka bugün çok önemli bir teknoloji haline geldi. İnsanlar bu teknolojiyi günlük hayatlarında sık sık kullanıyorlar.",
                    "Hastanelerde doktor yardımcılarına yardımcı oluyor. Öğretmenler dersleri daha iyi anlatabilmek için yapay zekayı kullanabilirler.",
                    "Gelecekte yapay zeka daha da yaygın olacaktır. Ancak insanlar bu teknoloji hakkında daha fazla bilgi sahibi olmalıdırlar."
                }),
                ImageUrl = "https://via.placeholder.com/600x400?text=Yapay+Zeka",
                Source = "Anadolu Ajansı",
                ReadTimeMinutes = 3,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-2),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                CategoryId = 3 // Bilim & Teknoloji
            },
            new Article
            {
                Title = "Milli Futbol Takımı Uluslararası Turnuvaya Katılacak",
                Slug = "milli-futbol-takimi-uluslararasi-turnuvaya-katilacak",
                Summary = "Türk milli futbol takımı bu ay başlayacak olan uluslararası turnuvaya hazırlanıyor. Oyuncuların formu çok iyi.",
                ContentJson = JsonSerializer.Serialize(new[]
                {
                    "Türkiye'nin milli futbol takımı büyük bir turnuvaya katılmaya hazırlanıyor.",
                    "Oyuncular antrenman yapıyor ve çok ciddi çalışıyorlar. Hepsi bu maçlarda iyi performans göstermek istiyor.",
                    "Taraftarlar takımı desteklemek için hazırlanıyor. Bu turnuva Türkiye için çok önemli olacak."
                }),
                ImageUrl = "https://via.placeholder.com/600x400?text=Futbol+Turnuvasi",
                Source = "Sporx",
                ReadTimeMinutes = 2,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow.AddDays(-1),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                CategoryId = 4 // Spor
            },
            new Article
            {
                Title = "Ünlü Yazar Yeni Kitabını Tanıttı",
                Slug = "unlu-yazar-yeni-kitabini-tanitti",
                Summary = "Türkiye'nin sevilen yazarlarından biri yeni romanını okuyucularıyla tanıştırdı. Kitap çok beğenildi.",
                ContentJson = JsonSerializer.Serialize(new[]
                {
                    "Tanınmış bir Türk yazarı geçen gün yeni kitabını herkese gösterdi.",
                    "Kitabın konusu günümüz Türkiye'sinde geçiyor. Birçok insan bu kitabı okumak istiyor.",
                    "Yazar kitabın yazılması sırasında neler düşündüğünü ve nasıl ilham aldığını anlattı. İnsanlar onun sözlerine dikkatle dinledi."
                }),
                ImageUrl = "https://via.placeholder.com/600x400?text=Kitap+Tanisilti",
                Source = "Haber Türk",
                ReadTimeMinutes = 3,
                IsPublished = true,
                PublishedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                CategoryId = 5 // Kültür
            }
        };

        context.Articles.AddRange(articles);
        context.SaveChanges();
    }
}
