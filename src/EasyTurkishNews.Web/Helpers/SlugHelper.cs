using System.Text.RegularExpressions;

namespace EasyTurkishNews.Web.Helpers;

/// <summary>
/// Utility class for generating URL-friendly slugs from Turkish text.
/// Handles Turkish special characters and normalization.
/// </summary>
public static class SlugHelper
{
    private const int MaxSlugLength = 100;

    private static readonly Dictionary<char, string> TurkishCharMap = new()
    {
        { 'ç', "c" }, { 'ğ', "g" }, { 'ı', "i" }, { 'ö', "o" }, { 'ş', "s" }, { 'ü', "u" },
        { 'Ç', "c" }, { 'Ğ', "g" }, { 'İ', "i" }, { 'Ö', "o" }, { 'Ş', "s" }, { 'Ü', "u" }
    };

    /// <summary>
    /// Generates a URL-friendly slug from the given text.
    /// </summary>
    /// <param name="text">The text to convert to a slug</param>
    /// <returns>A URL-safe slug</returns>
    public static string GenerateSlug(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        // Convert to lowercase
        var slug = text.ToLower().Trim();

        // Replace Turkish special characters
        slug = ReplaceTurkishCharacters(slug);

        // Remove invalid characters (keep only alphanumeric, spaces, and hyphens)
        slug = Regex.Replace(slug, @"[^a-z0-9\s-]", string.Empty);

        // Replace spaces with hyphens
        slug = Regex.Replace(slug, @"\s+", "-");

        // Remove multiple consecutive hyphens
        slug = Regex.Replace(slug, @"-+", "-");

        // Remove leading/trailing hyphens
        slug = slug.Trim('-');

        // Truncate to max length
        if (slug.Length > MaxSlugLength)
        {
            slug = slug.Substring(0, MaxSlugLength).TrimEnd('-');
        }

        return slug;
    }

    /// <summary>
    /// Replaces Turkish special characters with their ASCII equivalents.
    /// </summary>
    private static string ReplaceTurkishCharacters(string text)
    {
        var result = text;
        foreach (var kvp in TurkishCharMap)
        {
            result = result.Replace(kvp.Key.ToString(), kvp.Value);
        }
        return result;
    }

    /// <summary>
    /// Checks if a slug is valid (non-empty and contains only valid characters, no leading/trailing hyphens).
    /// </summary>
    public static bool IsValidSlug(string slug)
    {
        return !string.IsNullOrWhiteSpace(slug) && Regex.IsMatch(slug, @"^[a-z0-9]([a-z0-9-]*[a-z0-9])?$");
    }
}
