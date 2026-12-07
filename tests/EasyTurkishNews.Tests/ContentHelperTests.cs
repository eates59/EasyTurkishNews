using EasyTurkishNews.Web.Helpers;
using System.Text.Json;
using Xunit;

namespace EasyTurkishNews.Tests;

public class ContentHelperTests
{
    [Fact]
    public void ParagraphsToJson_WithMultipleParagraphs_ConvertsToJsonArray()
    {
        // Arrange
        var input = "First paragraph\r\nSecond paragraph\r\nThird paragraph";

        // Act
        var result = ContentHelper.ParagraphsToJson(input);

        // Assert
        var paragraphs = JsonSerializer.Deserialize<List<string>>(result);
        Assert.NotNull(paragraphs);
        Assert.Equal(3, paragraphs.Count);
        Assert.Equal("First paragraph", paragraphs[0]);
        Assert.Equal("Second paragraph", paragraphs[1]);
        Assert.Equal("Third paragraph", paragraphs[2]);
    }

    [Fact]
    public void ParagraphsToJson_WithEmptyLines_RemovesEmptyLines()
    {
        // Arrange
        var input = "First paragraph\r\n\r\n\r\nSecond paragraph\r\n\nThird paragraph";

        // Act
        var result = ContentHelper.ParagraphsToJson(input);

        // Assert
        var paragraphs = JsonSerializer.Deserialize<List<string>>(result);
        Assert.NotNull(paragraphs);
        Assert.Equal(3, paragraphs.Count);
    }

    [Fact]
    public void ParagraphsToJson_WithWhitespace_TrimsWhitespace()
    {
        // Arrange
        var input = "  First paragraph  \r\n  Second paragraph  \r\n  Third paragraph  ";

        // Act
        var result = ContentHelper.ParagraphsToJson(input);

        // Assert
        var paragraphs = JsonSerializer.Deserialize<List<string>>(result);
        Assert.NotNull(paragraphs);
        Assert.All(paragraphs, p => Assert.False(p.StartsWith(" ") || p.EndsWith(" ")));
    }

    [Fact]
    public void ParagraphsToJson_WithNullInput_ReturnsEmptyJsonArray()
    {
        // Act
        var result = ContentHelper.ParagraphsToJson(null!);

        // Assert
        var paragraphs = JsonSerializer.Deserialize<List<string>>(result);
        Assert.NotNull(paragraphs);
        Assert.Empty(paragraphs);
    }

    [Fact]
    public void ParagraphsToJson_WithEmptyInput_ReturnsEmptyJsonArray()
    {
        // Act
        var result = ContentHelper.ParagraphsToJson(string.Empty);

        // Assert
        var paragraphs = JsonSerializer.Deserialize<List<string>>(result);
        Assert.NotNull(paragraphs);
        Assert.Empty(paragraphs);
    }

    [Fact]
    public void JsonToParagraphs_WithValidJson_ConvertsBackToLineSeparated()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new[] { "First paragraph", "Second paragraph", "Third paragraph" });

        // Act
        var result = ContentHelper.JsonToParagraphs(json);

        // Assert
        var paragraphs = result.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
        Assert.Equal(3, paragraphs.Length);
        Assert.Equal("First paragraph", paragraphs[0]);
        Assert.Equal("Second paragraph", paragraphs[1]);
        Assert.Equal("Third paragraph", paragraphs[2]);
    }

    [Fact]
    public void JsonToParagraphs_WithNullInput_ReturnsEmptyString()
    {
        // Act
        var result = ContentHelper.JsonToParagraphs(null!);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void JsonToParagraphs_WithInvalidJson_ReturnsOriginalInput()
    {
        // Arrange
        var input = "This is not valid JSON";

        // Act
        var result = ContentHelper.JsonToParagraphs(input);

        // Assert
        Assert.Equal(input, result);
    }

    [Fact]
    public void GetParagraphs_WithValidJson_ReturnsList()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new[] { "Para 1", "Para 2", "Para 3" });

        // Act
        var result = ContentHelper.GetParagraphs(json);

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Para 1", result[0]);
        Assert.Equal("Para 2", result[1]);
        Assert.Equal("Para 3", result[2]);
    }

    [Fact]
    public void GetParagraphs_WithInvalidJson_ReturnsEmptyList()
    {
        // Act
        var result = ContentHelper.GetParagraphs("invalid json");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void GetParagraphs_WithNullInput_ReturnsEmptyList()
    {
        // Act
        var result = ContentHelper.GetParagraphs(null!);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void CalculateReadTimeMinutes_WithShortContent_ReturnsMinimumOne()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new[] { "Short text" });

        // Act
        var result = ContentHelper.CalculateReadTimeMinutes(json);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void CalculateReadTimeMinutes_WithLongerContent_CalculatesCorrectly()
    {
        // Arrange
        var longText = string.Concat(Enumerable.Repeat("word ", 450));
        var json = JsonSerializer.Serialize(new[] { longText });

        // Act
        var result = ContentHelper.CalculateReadTimeMinutes(json);

        // Assert
        Assert.True(result >= 2);
    }

    [Fact]
    public void CalculateReadTimeMinutes_WithEmptyContent_ReturnsOne()
    {
        // Arrange
        var json = JsonSerializer.Serialize(Array.Empty<string>());

        // Act
        var result = ContentHelper.CalculateReadTimeMinutes(json);

        // Assert
        Assert.Equal(1, result);
    }

    [Fact]
    public void GetParagraphCount_WithMultipleParagraphs_ReturnsCorrectCount()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new[] { "Para 1", "Para 2", "Para 3", "Para 4" });

        // Act
        var result = ContentHelper.GetParagraphCount(json);

        // Assert
        Assert.Equal(4, result);
    }

    [Fact]
    public void GetContentPreview_WithMultipleParagraphs_ReturnsPreview()
    {
        // Arrange
        var json = JsonSerializer.Serialize(new[] { "First paragraph", "Second paragraph", "Third paragraph" });

        // Act
        var result = ContentHelper.GetContentPreview(json, 2, 500);

        // Assert
        Assert.Contains("First paragraph", result);
        Assert.Contains("Second paragraph", result);
        Assert.DoesNotContain("Third paragraph", result);
    }

    [Fact]
    public void GetContentPreview_WithLongText_TruncatesToMaxLength()
    {
        // Arrange
        var longParagraph = string.Concat(Enumerable.Repeat("This is a very long paragraph that should be truncated. ", 20));
        var json = JsonSerializer.Serialize(new[] { longParagraph });

        // Act
        var result = ContentHelper.GetContentPreview(json, 1, 100);

        // Assert
        Assert.True(result.Length <= 104); // 100 + "..."
        Assert.EndsWith("...", result);
    }

    [Fact]
    public void ParagraphsToJson_AndJsonToParagraphs_RoundTrip()
    {
        // Arrange
        var original = "First paragraph\r\nSecond paragraph\r\nThird paragraph";

        // Act
        var json = ContentHelper.ParagraphsToJson(original);
        var result = ContentHelper.JsonToParagraphs(json);

        // Assert
        Assert.Equal(original, result);
    }
}
