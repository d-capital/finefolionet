namespace Finefolio.ValuationApi.Models;

/// <summary>A URL included in the generated sitemap.</summary>
public sealed record SitemapEntryDto
{
    public int Id { get; init; }
    public string Loc { get; init; } = string.Empty;
    public DateTimeOffset? LastModified { get; init; }
}
