using System.Globalization;
using System.Xml.Linq;
using Finefolio.ValuationApi.Models;
using Finefolio.ValuationApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Finefolio.ValuationApi.Controllers;

[ApiController]
[Route("sitemap")]
public sealed class SitemapController : ControllerBase
{
    private const string SitemapNamespace = "http://www.sitemaps.org/schemas/sitemap/0.9";
    private const string CanonicalHost = "valestor.com";
    private readonly ISitemapRepository _repository;

    public SitemapController(ISitemapRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Returns the generated sitemap in XML format.</summary>
    [HttpGet("/sitemap.xml")]
    [Produces("application/xml")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetXml(CancellationToken cancellationToken)
    {
        var entries = await _repository.GetAllAsync(cancellationToken);
        var document = new XDocument(
            new XElement(XName.Get("urlset", SitemapNamespace),
                entries.Select(entry =>
                    new XElement(XName.Get("url", SitemapNamespace),
                        new XElement(XName.Get("loc", SitemapNamespace), entry.Loc),
                        entry.LastModified is { } lastModified
                            ? new XElement(XName.Get("lastmod", SitemapNamespace),
                                lastModified.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                            : null))));

        return Content(document.ToString(SaveOptions.DisableFormatting), "application/xml");
    }

    /// <summary>Returns all sitemap entries.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SitemapEntryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SitemapEntryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entries = await _repository.GetAllAsync(cancellationToken);
        return Ok(entries);
    }

    /// <summary>Returns a sitemap entry by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SitemapEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SitemapEntryDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var entry = await _repository.GetByIdAsync(id, cancellationToken);
        return entry is null ? NotFound() : Ok(entry);
    }

    /// <summary>Creates a sitemap entry.</summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(SitemapEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SitemapEntryDto>> Create(
        [FromBody] SitemapEntryWriteRequest request,
        CancellationToken cancellationToken)
    {
        if (!IsCanonicalUrl(request.Loc))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid sitemap URL",
                Detail = $"Sitemap URLs must use https://{CanonicalHost}."
            });
        }

        var entry = await _repository.CreateAsync(request, cancellationToken);
        return entry is null
            ? Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Sitemap URL already exists."
            })
            : CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    /// <summary>Replaces a sitemap entry by ID.</summary>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(SitemapEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SitemapEntryDto>> UpdateById(
        int id,
        [FromBody] SitemapEntryWriteRequest request,
        CancellationToken cancellationToken)
    {
        if (!IsCanonicalUrl(request.Loc))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid sitemap URL",
                Detail = $"Sitemap URLs must use https://{CanonicalHost}."
            });
        }

        var entry = await _repository.UpdateByIdAsync(id, request, cancellationToken);
        if (entry is not null)
        {
            return Ok(entry);
        }

        return await _repository.ExistsByIdAsync(id, cancellationToken)
            ? Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Sitemap URL already exists."
            })
            : NotFound();
    }

    private static bool IsCanonicalUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps &&
        uri.IsDefaultPort &&
        uri.Host.Equals(CanonicalHost, StringComparison.OrdinalIgnoreCase) &&
        string.IsNullOrEmpty(uri.UserInfo);
}
