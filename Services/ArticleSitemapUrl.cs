namespace Finefolio.ValuationApi.Services;

public static class ArticleSitemapUrl
{
    private const string CanonicalBaseUrl = "https://valestor.com";

    public static string Build(string language, string urlName)
    {
        var languagePrefix = language.Equals("en", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : $"/{Uri.EscapeDataString(language)}";

        return $"{CanonicalBaseUrl}{languagePrefix}/article/{Uri.EscapeDataString(urlName)}";
    }
}
