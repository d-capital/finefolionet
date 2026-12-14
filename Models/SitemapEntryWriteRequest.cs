using System.ComponentModel.DataAnnotations;

namespace Finefolio.ValuationApi.Models;

/// <summary>Fields used to create or replace a sitemap URL.</summary>
public sealed record SitemapEntryWriteRequest
{
    [Required]
    [Url]
    public required string Loc { get; init; }

    public DateTimeOffset? LastModified { get; init; }
}
