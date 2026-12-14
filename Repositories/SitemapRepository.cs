using Dapper;
using Finefolio.ValuationApi.Models;
using Npgsql;

namespace Finefolio.ValuationApi.Repositories;

public sealed class SitemapRepository : ISitemapRepository
{
    private readonly string _connectionString;

    public SitemapRepository(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is not configured.");
    }

    public async Task<IReadOnlyList<SitemapEntryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        const string sql = """
            SELECT id, loc, last_modified AS "LastModified"
            FROM sitemap_entry
            ORDER BY loc;
            """;

        var entries = await conn.QueryAsync<SitemapEntryDto>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return entries.AsList();
    }

    public async Task<SitemapEntryDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        const string sql = """
            SELECT id, loc, last_modified AS "LastModified"
            FROM sitemap_entry
            WHERE id = @id;
            """;

        return await conn.QuerySingleOrDefaultAsync<SitemapEntryDto>(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }

    public async Task<SitemapEntryDto?> CreateAsync(
        SitemapEntryWriteRequest request,
        CancellationToken cancellationToken)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        const string sql = """
            INSERT INTO sitemap_entry (loc, last_modified)
            VALUES (@Loc, @LastModified)
            ON CONFLICT (loc) DO NOTHING
            RETURNING id, loc, last_modified AS "LastModified";
            """;

        return await conn.QuerySingleOrDefaultAsync<SitemapEntryDto>(
            new CommandDefinition(sql, request, cancellationToken: cancellationToken));
    }

    public async Task<SitemapEntryDto?> UpdateByIdAsync(
        int id,
        SitemapEntryWriteRequest request,
        CancellationToken cancellationToken)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        const string sql = """
            UPDATE sitemap_entry
            SET loc = @Loc,
                last_modified = @LastModified
            WHERE id = @id
              AND NOT EXISTS (
                  SELECT 1
                  FROM sitemap_entry existing
                  WHERE existing.loc = @Loc AND existing.id <> @id
              )
            RETURNING id, loc, last_modified AS "LastModified";
            """;

        return await conn.QuerySingleOrDefaultAsync<SitemapEntryDto>(
            new CommandDefinition(sql, new { id, request.Loc, request.LastModified },
                cancellationToken: cancellationToken));
    }

    public async Task<bool> ExistsByIdAsync(int id, CancellationToken cancellationToken)
    {
        await using var conn = new NpgsqlConnection(_connectionString);
        const string sql = "SELECT EXISTS (SELECT 1 FROM sitemap_entry WHERE id = @id);";

        return await conn.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { id }, cancellationToken: cancellationToken));
    }
}
