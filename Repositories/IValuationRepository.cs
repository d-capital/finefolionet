using Finefolio.ValuationApi.Models;

namespace Finefolio.ValuationApi.Repositories;

public interface IValuationRepository
{
    Task<IReadOnlyList<StockScreenerCandidateResponse>> GetScreenerCandidatesAsync(
        decimal minDividend,
        decimal minEps,
        string? exchange,
        CancellationToken cancellationToken);
    Task<AssetDto?> GetAssetDataAsync(string exchange, string ticker, string lang);
    Task<double?> GetAverageBroadIndexPegAsync(string exchange);
    Task<double?> GetAverageBroadIndexPeAsync(string exchange);
    Task<double?> GetAverageSectorPegAsync(
        string exchange,
        string language,
        string sector,
        CancellationToken cancellationToken = default);
    Task<double?> GetAverageSectorPeAsync(
        string exchange,
        string language,
        string sector,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SectorPegResponse>> GetSectorPegsAsync(
        string? market,
        CancellationToken cancellationToken);
    Task<IList<NetProfitHistoryDto>> GetNetIncomeHistoryAsync(int assetId);
    Task<IList<FreeCashFlowHistoryDto>> GetFreeCashFlowHistoryAsync(int assetId);
    Task<IList<PriceEarningsHistoryDto>> GetPriceEarningsHistoryAsync(int assetId);
    Task<IList<AssetLabelDto>> GetAssetLabelsAsync(int assetId);
    Task<IList<AssetDto>> GetAssetsByExchangeAsync(string exchange);
    Task UpdateAssetPriceAsync(int assetId, decimal close, DateTime closeLastUpdated);
    Task UpdateAssetMetadataAsync(
        int assetId,
        string? description,
        string? country,
        decimal? close,
        DateTime? closeLastUpdated,
        decimal? marketCapBasic,
        long? totalSharesOutstandingFundamental,
        decimal? earningsPerShareBasicTtm,
        decimal? beta,
        decimal? priceEarningsTtm,
        decimal? dividendsYield,
        decimal? freeCashFlowFy,
        decimal? debtToEquity,
        decimal? interestRateOnDebt,
        decimal? netDebt,
        decimal? equity,
        decimal? debt);
    Task RecalculateBroadIndexMetricsAsync(CancellationToken cancellationToken);
    Task UpsertNetIncomeAsync(int assetId, int year, double value);
    Task UpsertFreeCashFlowAsync(int assetId, int year, double value);
    Task UpsertPriceEarningsAsync(int assetId, int year, double value);
}
