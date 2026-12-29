namespace Finefolio.ValuationApi.Models;

public class ValuationDto
{
    public double? FairPrice { get; set; }
    public double? ResultPercent { get; set; }
    public string? ResultLabel { get; set; }
    public string? Formula { get; set; }
    public string? Explanation { get; set; }
    public List<NetProfitHistoryDto>? NetProfitHistory { get; set; }
    public AverageGrowthDto? AvgGrowth { get; set; }
    public double? Peg { get; set; }
    public double? AveragePeg { get; set; }
    public double? AverageSectorPeg { get; set; }
    public double? AveragePe { get; set; }
    public double? AverageSectorPe { get; set; }
    public double? AverageHistoricPe { get; set; }
    public IList<PriceEarningsHistoryDto>? PriceEarningsHistory { get; set; }
}