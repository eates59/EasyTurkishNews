using System.Text.Json;

namespace EasyTurkishNews.Web.Helpers;

/// <summary>
/// Utility class for handling article content serialization and deserialization.
/// Manages conversion between line-separated paragraphs and JSON arrays.
/// </summary>
public static class ContentHelper
{
    /// <summary>
    /// Converts line-separated paragraph text to a JSON array string.
    /// Removes empty lines and trims whitespace from each paragraph.
    /// </summary>
    /// <param name="paragraphText">Line-separated paragraph text</param>
    /// <returns>JSON array string of paragraphs</returns>
    public static string ParagraphsToJson(string paragraphText)
    {
        if (string.IsNullOrWhiteSpace(paragraphText))
            return JsonSerializer.Serialize(Array.Empty<string>());

        var paragraphs = paragraphText
            .Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => !string.IsNullOrEmpty(p))
            .ToList();

        return JsonSerializer.Serialize(paragraphs);
    }

    /// <summary>
    /// Converts a JSON array string of paragraphs back to line-separated text.
    /// </summary>
    /// <param name="jsonContent">JSON array string of paragraphs</param>
    /// <returns>Line-separated paragraph text</returns>
    public static string JsonToParagraphs(string jsonContent)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
            return string.Empty;

        try
        {
            var paragraphs = JsonSerializer.Deserialize<List<string>>(jsonContent);
            return paragraphs != null ? string.Join(Environment.NewLine, paragraphs) : string.Empty;
        }
        catch
        {
            return jsonContent;
        }
    }

    /// <summary>
    /// Deserializes JSON content to a list of paragraph strings.
    /// </summary>
    /// <param name="jsonContent">JSON array string of paragraphs</param>
    /// <returns>List of paragraphs, or empty list if parsing fails</returns>
    public static List<string> GetParagraphs(string jsonContent)
    {
        if (string.IsNullOrWhiteSpace(jsonContent))
            return new List<string>();

        try
        {
            var paragraphs = JsonSerializer.Deserialize<List<string>>(jsonContent);
            return paragraphs ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    /// <summary>
    /// Estimates read time in minutes based on paragraph content.
    /// Uses average reading speed of 200 words per minute.
    /// </summary>
    /// <param name="jsonContent">JSON array string of paragraphs</param>
    /// <returns>Estimated read time in minutes (minimum 1)</returns>
    public static int CalculateReadTimeMinutes(string jsonContent)
    {
        var paragraphs = GetParagraphs(jsonContent);
        if (paragraphs.Count == 0)
            return 1;

        var wordCount = paragraphs.Sum(p =>
            p.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length
        );

        // Assuming 200 words per minute average reading speed
        return Math.Max(1, wordCount / 200);
    }

    /// <summary>
    /// Gets the paragraph count from JSON content.
    /// </summary>
    /// <param name="jsonContent">JSON array string of paragraphs</param>
    /// <returns>Number of paragraphs</returns>
    public static int GetParagraphCount(string jsonContent)
    {
        return GetParagraphs(jsonContent).Count;
    }

    /// <summary>
    /// Gets a preview of the content (first N paragraphs joined).
    /// </summary>
    /// <param name="jsonContent">JSON array string of paragraphs</param>
    /// <param name="paragraphCount">Number of paragraphs to include in preview</param>
    /// <param name="maxLength">Maximum character length of preview</param>
    /// <returns>Content preview string</returns>
    public static string GetContentPreview(string jsonContent, int paragraphCount = 2, int maxLength = 500)
    {
        var paragraphs = GetParagraphs(jsonContent)
            .Take(paragraphCount)
            .ToList();

        var preview = string.Join(" ", paragraphs);
        if (preview.Length > maxLength)
        {
            preview = preview.Substring(0, maxLength).TrimEnd() + "...";
        }

        return preview;
    }
}
