using EasyTurkishNews.Web.Helpers;
using Xunit;

namespace EasyTurkishNews.Tests;

public class SlugHelperTests
{
    [Theory]
    [InlineData("Yapay Zeka İnsan Hayatını Nasıl Değiştiriyor?", "yapay-zeka-insan-hayatini-nasil-degistiriyor")]
    [InlineData("Milli Futbol Takımı Uluslararası Turnuvaya Katılacak", "milli-futbol-takimi-uluslararasi-turnuvaya-katilacak")]
    [InlineData("Ünlü Yazar Yeni Kitabını Tanıttı", "unlu-yazar-yeni-kitabini-tanitti")]
    [InlineData("hello-world", "hello-world")]
    [InlineData("UPPERCASE TEXT", "uppercase-text")]
    [InlineData("Multiple   Spaces", "multiple-spaces")]
    [InlineData("---multiple---hyphens---", "multiple-hyphens")]
    [InlineData("", "")]
    [InlineData("   ", "")]
    public void GenerateSlug_WithVariousInputs_ReturnsCorrectSlug(string input, string expected)
    {
        // Act
        var result = SlugHelper.GenerateSlug(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GenerateSlug_WithTurkishCharacters_RemovesAndReplacesProperly()
    {
        // Arrange
        var input = "Çevre, Ğini, İçinde, Ödül, Şirket, Ürün";

        // Act
        var result = SlugHelper.GenerateSlug(input);

        // Assert
        Assert.Equal("cevre-gini-icinde-odul-sirket-urun", result);
    }

    [Fact]
    public void GenerateSlug_WithSpecialCharacters_RemovesInvalidCharacters()
    {
        // Arrange
        var input = "Test@#$%Article!@#$%";

        // Act
        var result = SlugHelper.GenerateSlug(input);

        // Assert
        Assert.Equal("testarticle", result);
    }

    [Fact]
    public void GenerateSlug_WithLongText_TruncatesToMaxLength()
    {
        // Arrange
        var input = string.Concat(Enumerable.Repeat("very-long-text-", 10));

        // Act
        var result = SlugHelper.GenerateSlug(input);

        // Assert
        Assert.True(result.Length <= 100);
        Assert.False(result.StartsWith("-"), "Slug should not start with hyphen");
        Assert.False(result.EndsWith("-"), "Slug should not end with hyphen");
    }

    [Theory]
    [InlineData("valid-slug-123", true)]
    [InlineData("another-valid-slug", true)]
    [InlineData("slug", true)]
    [InlineData("", false)]
    [InlineData("-invalid-start", false)]
    [InlineData("invalid-end-", false)]
    [InlineData("invalid_slug", false)]
    [InlineData("invalid slug", false)]
    public void IsValidSlug_WithVariousInputs_ReturnsCorrectValidation(string slug, bool expected)
    {
        // Act
        var result = SlugHelper.IsValidSlug(slug);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GenerateSlug_WithNullInput_ReturnsEmptyString()
    {
        // Act
        var result = SlugHelper.GenerateSlug(null!);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void GenerateSlug_PreservesHyphensBetweenWords()
    {
        // Arrange
        var input = "test-article-name";

        // Act
        var result = SlugHelper.GenerateSlug(input);

        // Assert
        Assert.Equal("test-article-name", result);
    }
}
