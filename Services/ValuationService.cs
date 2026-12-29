using Finefolio.ValuationApi.Models;
using Finefolio.ValuationApi.Repositories;

namespace Finefolio.ValuationApi.Services;

public class ValuationService : IValuationService
{
    private readonly IValuationRepository _repository;
    private readonly PriceService _priceService;

    public ValuationService(IValuationRepository repository, PriceService priceService)
    {
        _repository = repository;
        _priceService = priceService;
    }

    public async Task<IReadOnlyList<StockScreenerCandidateResponse>> GetScreenerCandidatesAsync(
        decimal minDividend,
        decimal minEps,
        string? exchange,
        CancellationToken cancellationToken)
    {
        var exchangeFilter = string.IsNullOrWhiteSpace(exchange) ? null : exchange.Trim();
        return await _repository.GetScreenerCandidatesAsync(minDividend, minEps, exchangeFilter, cancellationToken);
    }

    public Task<IReadOnlyList<SectorPegResponse>> GetSectorPegsAsync(
        string? market,
        CancellationToken cancellationToken)
    {
        var marketFilter = string.IsNullOrWhiteSpace(market) ? null : market.Trim().ToUpperInvariant();
        return _repository.GetSectorPegsAsync(marketFilter, cancellationToken);
    }

    public async Task<ValuationResultDto?> GetValuationAsync(string exchange, string ticker, string lang)
    {
        var assetDto = await _repository.GetAssetDataAsync(exchange, ticker, lang);

        var netProfitHistory = null as IEnumerable<NetProfitHistoryDto>;
        IList<PriceEarningsHistoryDto>? priceEarningsHistory = null;
        if (assetDto != null)
        {
            netProfitHistory = await _repository.GetNetIncomeHistoryAsync(assetDto.Id);
            priceEarningsHistory = await _repository.GetPriceEarningsHistoryAsync(assetDto.Id);
        }

        var assetLabels = null as IEnumerable<AssetLabelDto>;
        if (assetDto != null)
        {
            assetLabels = await _repository.GetAssetLabelsAsync(assetDto.Id);
        }

        var sectorLabel = assetLabels?.Where(l => l?.Language == lang && l?.Label == "sector").FirstOrDefault()?.Value;
        var industryLabel = assetLabels?.Where(l => l?.Language == lang && l?.Label == "industry").FirstOrDefault()?.Value;
        var sectorLanguage = lang;

        if (exchange != "MOEX" && lang == "ru")
        {
            sectorLabel = assetLabels?.Where(l => l?.Language == "en" && l?.Label == "sector").FirstOrDefault()?.Value;
            industryLabel = assetLabels?.Where(l => l?.Language == "en" && l?.Label == "industry").FirstOrDefault()?.Value;
            sectorLanguage = "en";
        }

        var price = 0m;
        if (!string.IsNullOrEmpty(exchange) && !string.IsNullOrEmpty(ticker))
        {
            try
            {
                var priceResult = await _priceService.GetPriceAsync(exchange, ticker);
                price = priceResult.Price;
            }
            catch
            {
                price = assetDto?.Close ?? 0m;
            }
        }

        var country = assetDto?.Country ?? string.Empty;
        var capitalization = assetDto?.MarketCapBasic ?? 0;
        var peTtm = assetDto?.PriceEarningsTtm ?? 0;
        var debtToEquity = assetDto?.DebtToEquity ?? 0;
        if (exchange == "MOEX")
        {
            country = "Russia";
            capitalization = assetDto?.Issue * assetDto?.Close ?? 0;
            peTtm = assetDto?.Close / assetDto?.EarningsPerShareBasicTtm ?? 0;
            debtToEquity = assetDto?.Equity != 0 ? assetDto?.Debt / assetDto?.Equity ?? 0 : 0;
        }

        var effectivePrice = price > 0 ? price : assetDto?.Close ?? 0m;

        var stockInfo = new StockInfoDto
        {
            Name = assetDto?.Description ?? string.Empty,
            Ticker = assetDto?.Ticker ?? string.Empty,
            Exchange = assetDto?.Exchange ?? string.Empty,
            Price = effectivePrice,
            Country = country,
            Capitalization = capitalization,
            Sector = sectorLabel ?? string.Empty,
            Industry = industryLabel ?? string.Empty,
            EpsTtm = assetDto?.EarningsPerShareBasicTtm ?? 0,
            PeTtm = peTtm,
            DividendYield = assetDto?.DividendsYield ?? 0,
            FreeCashFlow = assetDto?.FreeCashFlowFy ?? 0,
            DebtToEquity = debtToEquity,
            InterestExpense = assetDto?.InterestExpense ?? 0,
            NetIncome5yCagr = assetDto?.NetIncome5yCagr,
            IsBroadIndexPart = assetDto?.IsBroadIndexPart ?? false
        };

        AverageGrowthDto? averageGrowth = null;
        if (netProfitHistory != null)
        {
            averageGrowth = CalculateAverageGrowth(netProfitHistory.ToList());
        }

        var valuation = FillValuation(
            (double?)stockInfo.EpsTtm,
            averageGrowth,
            netProfitHistory?.ToList(),
            (double)stockInfo.Price,
            (double?)stockInfo.PeTtm);
        valuation.Peg = assetDto?.Peg ?? valuation.Peg;
        valuation.PriceEarningsHistory = priceEarningsHistory;
        valuation.AverageHistoricPe = priceEarningsHistory is { Count: > 0 }
            ? priceEarningsHistory
                .OrderByDescending(item => item.Year)
                .Take(5)
                .Average(item => item.Value)
            : null;
        if (assetDto?.Exchange is not null)
        {
            valuation.AveragePeg = await _repository.GetAverageBroadIndexPegAsync(assetDto.Exchange);
            valuation.AveragePe = await _repository.GetAverageBroadIndexPeAsync(assetDto.Exchange);
            if (!string.IsNullOrEmpty(sectorLabel))
            {
                valuation.AverageSectorPeg = await _repository.GetAverageSectorPegAsync(
                    assetDto.Exchange,
                    sectorLanguage,
                    sectorLabel);
                valuation.AverageSectorPe = await _repository.GetAverageSectorPeAsync(
                    assetDto.Exchange,
                    sectorLanguage,
                    sectorLabel);
            }
        }

        var isPreviousDayData = stockInfo.Price == 0;

        return new ValuationResultDto
        {
            StockInfo = stockInfo,
            Valuation = valuation,
            IsPreviousDayData = isPreviousDayData
        };
    }


    public async Task<decimal> CalculateCapm(string exchange, string ticker, decimal rm, decimal rf, double beta)
    {
        double expected = (double)rf + beta * ((double)rm - (double)rf);
        return (decimal)expected;
    }

    public async Task<decimal> CalculateMarketValueOfDebt(decimal totalDebt, decimal interestExpense, decimal interestRateOnDebt, int numberOfYears)
    {
        if (totalDebt <= 0 || interestExpense == 0)
        {
            return 0m;
        }

        if (interestRateOnDebt <= 0)
        {
            return totalDebt;
        }

        // Avoid passing decimal to Math.Pow by converting interestRateOnDebt to double
        double rateDouble = (double)interestRateOnDebt;
        double discountFactorNeg = Math.Pow(1.0 + rateDouble, -numberOfYears);
        double discountFactorPos = Math.Pow(1.0 + rateDouble, numberOfYears);

        // Convert back to decimal for the rest of the calculation
        decimal dfNeg = (decimal)discountFactorNeg;
        decimal dfPos = (decimal)discountFactorPos;

        var marketValueOfDebt = (interestExpense * (1 - dfNeg) / interestRateOnDebt) + (totalDebt / dfPos);
        return marketValueOfDebt;
    }

    public async Task<decimal> CalculateWacc(decimal equityValue, decimal debtValue, decimal taxRate, decimal costOfEquity, decimal costOfDebt)
    {
        decimal nonNegativeEquityValue = Math.Max(equityValue, 0m);
        decimal nonNegativeDebtValue = Math.Max(debtValue, 0m);
        decimal totalCapital = nonNegativeEquityValue + nonNegativeDebtValue;
        if (totalCapital == 0)
        {
            return 0m;
        }

        decimal wacc = (nonNegativeEquityValue / totalCapital) * costOfEquity
            + (nonNegativeDebtValue / totalCapital) * costOfDebt * (1 - taxRate);
        return wacc;
    }

    public async Task<DcfDto> CalculateDcf(decimal fcf, double growthRate, int years, decimal discountRate, decimal terminalGrowth, decimal netDebt, decimal sharesOutstanding)
    {
        double normalizedGrowthRate = Math.Abs(growthRate) > 1.0
            ? growthRate / 100.0
            : growthRate;

        decimal normalizedTerminalGrowth = Math.Abs(terminalGrowth) > 1m
            ? terminalGrowth / 100m
            : terminalGrowth;

        decimal lastFcf = fcf;
        decimal enterpriseValue = 0m;
        decimal terminalValue = 0m;
        decimal presentValueOfTerminalValue = 0m;
        var projections = new List<DcfProjectionDto>();

        // Project and discount FCF
        for (int year = 1; year <= years; year++)
        {
            decimal projectedFcf =
                lastFcf * (decimal)Math.Pow(1 + normalizedGrowthRate, year);

            decimal discountFactor =
                1m / (decimal)Math.Pow(1.0 + (double)discountRate, year);

            decimal pvFcf = projectedFcf * discountFactor;

            enterpriseValue += pvFcf;
            projections.Add(new DcfProjectionDto
            {
                Year = year,
                ProjectedFcf = projectedFcf,
                PresentValue = pvFcf
            });

            // Terminal value in the final projection year
            if (year == years && discountRate > normalizedTerminalGrowth)
            {
                terminalValue =
                    projectedFcf * (1m + normalizedTerminalGrowth) /
                    (discountRate - normalizedTerminalGrowth);

                presentValueOfTerminalValue =
                    terminalValue / (decimal)Math.Pow(1.0 + (double)discountRate, years);

                enterpriseValue += presentValueOfTerminalValue;
            }
        }

        decimal equityValue = enterpriseValue - netDebt;
        decimal fairValuePerShare = sharesOutstanding > 0
            ? equityValue / sharesOutstanding
            : 0m;

        DcfDto dcfDto = new DcfDto
        {
            EnterpriseValue = enterpriseValue,
            EquityValue = equityValue,
            FairValue = fairValuePerShare,
            TerminalValue = terminalValue,
            PresentValueOfTerminalValue = presentValueOfTerminalValue,
            Projections = projections
        };

        return dcfDto;
    }

    public async Task<DcfResultDto?> GetDcfValuationAsync(string exchange, string ticker, string lang)
    {
        var assetDto = await _repository.GetAssetDataAsync(exchange, ticker, lang);
        double beta = (double)(assetDto?.Beta ?? 1.0m);
        // Await the CAPM calculation to get a decimal value
        decimal capm;
        decimal riskFreeRate = 0m;
        decimal marketRate = 0m;
        if (exchange == "MOEX")
        {
            riskFreeRate = 0.1648m;
            marketRate = 0.2498m;
        }
        else
        {
            riskFreeRate = 0.0496m;
            marketRate = 0.0943m;
        }
        capm = await CalculateCapm(exchange, ticker, marketRate, riskFreeRate, beta);

        var freeCashFlowHistory = null as IEnumerable<FreeCashFlowHistoryDto>;
        if (assetDto != null)
        {
            freeCashFlowHistory = await _repository.GetFreeCashFlowHistoryAsync(assetDto.Id);
        }

        var price = 0m;
        if (!string.IsNullOrEmpty(exchange) && !string.IsNullOrEmpty(ticker))
        {
            try
            {
                var priceResult = await _priceService.GetPriceAsync(exchange, ticker);
                price = priceResult.Price;
            }
            catch
            {
                price = assetDto?.Close ?? 0m;
            }
        }

        var country = assetDto?.Country ?? string.Empty;
        var capitalization = assetDto?.MarketCapBasic ?? 0;
        var peTtm = assetDto?.PriceEarningsTtm ?? 0;
        var debtToEquity = assetDto?.DebtToEquity ?? 0;
        if (exchange == "MOEX")
        {
            country = "Russia";
            capitalization = assetDto?.Issue * assetDto?.Close ?? 0;
            peTtm = assetDto?.Close / assetDto?.EarningsPerShareBasicTtm ?? 0;
            debtToEquity = assetDto?.Equity != 0 ? assetDto?.Debt / assetDto?.Equity ?? 0 : 0;
        }

        var effectivePrice = price > 0 ? price : assetDto?.Close ?? 0m;

        decimal interestExpense = assetDto?.InterestExpense ?? 0;
        decimal totalDebt = assetDto?.Debt ?? 0;
        decimal interestRateOnDebt = assetDto?.InterestRateOnDebt ?? 0;
        int numberOfYears = 3; // Example number of years for DCF calculation

        // Await the debt market value calculation
        var debtValue = await CalculateMarketValueOfDebt(totalDebt, interestExpense, interestRateOnDebt, numberOfYears);

        decimal taxRate = 0.21m;
        if (exchange == "MOEX")
        {
            taxRate = 0.25m;
        }
        // Await the WACC calculation
        var wacc = await CalculateWacc(capitalization, debtValue, taxRate, capm, interestRateOnDebt);

        AverageGrowthDto? averageGrowth = null;
        if (freeCashFlowHistory != null)
        {
            averageGrowth = CalculateAverageGrowth(freeCashFlowHistory.ToList());
        }

        decimal terminalGrowth = 0.0m;
        if (exchange == "MOEX")
        {
            terminalGrowth = 0.01m; // Russian GDP Growth Rate 2025
        }
        else 
        {
            terminalGrowth = 0.023m; // US GDP Growth Rate 2025
        }

        // Await the async DCF calculation and convert decimal -> double?
        DcfDto dcf = await CalculateDcf(
            assetDto?.FreeCashFlowFy ?? 0,
            averageGrowth?.ThreeYears ?? 0,
            3,
            wacc,
            terminalGrowth,
            assetDto?.NetDebt ?? 0,
            assetDto?.Issue ?? 0
        );

        DcfResultDto dcfResultDto = new DcfResultDto
        {
            Beta = (double?)assetDto?.Beta,
            RiskFreeRate = (double?)riskFreeRate,
            MarketRate = (double?)marketRate,
            Capm = (double?)capm,
            Equity = (double?)assetDto?.Equity,
            Debt = (double?)assetDto?.Debt,
            TaxRate = (double?)taxRate,
            InterestRateOnDebt = (double?)assetDto?.InterestRateOnDebt,
            AverageGrowthRate = averageGrowth?.FiveYears,
            TerminalGrowthRate = (double?)terminalGrowth,
            EnterpriseValue = (double?)dcf.EnterpriseValue,
            NetDebt = (double?)assetDto?.NetDebt,
            EquityValue = (double?)dcf.EquityValue,
            SharesOutstanding =assetDto?.Issue,
            FairValue = (double?)dcf.FairValue,
            MarketValueOfDebt = (double)debtValue,
            Wacc = (double)wacc,
            TerminalValue = (double?)dcf.TerminalValue,
            PresentValueOfTerminalValue = (double?)dcf.PresentValueOfTerminalValue,
            Projections = dcf.Projections
        };
        return dcfResultDto;
    }

    public static double CalculateCagr(double beginningValue, double endingValue, double numberOfYears)
    {
        if (numberOfYears <= 0)
        {
            throw new ArgumentException("Number of years must be greater than zero.", nameof(numberOfYears));
        }

        if (beginningValue == 0)
        {
            beginningValue = 0.1;
        }

        double cagr;

        if (endingValue < 0 && beginningValue < 0)
        {
            /*
             * Calculates CAGR for negative start and end value:
             * ((|Ending / Beginning|)^(1/n) - 1) * -1
             */
            double ratio = Math.Abs(endingValue / beginningValue);

            if (Math.Abs(endingValue) < Math.Abs(beginningValue))
            {
                cagr = (Math.Pow(ratio, 1.0 / numberOfYears) - 1) * -1;
            }
            else
            {
                cagr = Math.Pow(ratio, 1.0 / numberOfYears) - 1;
            }
        }
        else
        {
            /*
             * Calculates CAGR based on formula:
             * ((Ending - Beginning + |Beginning|) / |Beginning|)^(1/n) - 1
             */
            double absBeg = Math.Abs(beginningValue);
            double numerator = endingValue - beginningValue + absBeg;
            double ratio = numerator / absBeg;

            if (ratio < 0)
            {
                cagr = (Math.Pow(Math.Abs(ratio), 1.0 / numberOfYears) - 1) * -1;
            }
            else
            {
                cagr = Math.Pow(ratio, 1.0 / numberOfYears) - 1;
            }
        }

        return cagr;
    }

    public static AverageGrowthDto CalculateAverageGrowth(List<NetProfitHistoryDto> history)
    {
        return CalculateAverageGrowth(history.Select(item => (item.Year, item.Value)));
    }

    public static AverageGrowthDto CalculateAverageGrowth(List<FreeCashFlowHistoryDto> history)
    {
        return CalculateAverageGrowth(history.Select(item => (item.Year, item.Value)));
    }

    private static AverageGrowthDto CalculateAverageGrowth(IEnumerable<(int? Year, double? Value)> history)
    {
        // Ensure chronological order
        var orderedHistory = history.OrderBy(x => x.Year).ToList();

        if (orderedHistory.Count < 2)
        {
            return new AverageGrowthDto
            {
                Ttm = null,
                ThreeYears = null,
                FiveYears = null
            };
        }

        // Compute YoY growths (currently unused, but kept to match the Python implementation)
        var yoyGrowths = new List<double>();

        for (int i = 1; i < orderedHistory.Count; i++)
        {
            double prev = orderedHistory[i - 1].Value ?? 0;
            double curr = orderedHistory[i].Value ?? 0;

            if (prev != 0)
            {
                yoyGrowths.Add(CalculateCagr(prev, curr, 2));
            }
        }

        // Last year's CAGR (TTM)
        double? ttmGrowth = orderedHistory.Count >= 2
            ? CalculateCagr(
                orderedHistory[^2].Value ?? 0,
                orderedHistory[^1].Value ?? 0,
                2)
            : null;

        // Three-year CAGR
        double? threeYearsGrowth = orderedHistory.Count >= 3
            ? CalculateCagr(
                orderedHistory[^3].Value ?? 0,
                orderedHistory[^1].Value ?? 0,
                3)
            : null;

        // Five-year CAGR
        double? fiveYearsGrowth = orderedHistory.Count >= 5
            ? CalculateCagr(
                orderedHistory[^5].Value ?? 0,
                orderedHistory[^1].Value ?? 0,
                5)
            : null;

        return new AverageGrowthDto
        {
            Ttm = ttmGrowth.HasValue
                ? Math.Round(ttmGrowth.Value * 100, 2)
                : null,

            ThreeYears = threeYearsGrowth.HasValue
                ? Math.Round(threeYearsGrowth.Value * 100, 2)
                : null,

            FiveYears = fiveYearsGrowth.HasValue
                ? Math.Round(fiveYearsGrowth.Value * 100, 2)
                : null
        };
    }
    public static ValuationDto FillValuation(
        double? epsTtm,
        AverageGrowthDto? averageGrowth,
        List<NetProfitHistoryDto>? netProfitHistory,
        double price,
        double? peTtm)
    {
        double? calcEpsTtm = epsTtm is < 0 ? 0 : epsTtm;
        double? calcAvgGrowthRate = averageGrowth?.FiveYears is double growth
            ? Math.Min(Math.Max(growth, 0), 25)
            : null;

        double? fairPrice = null;
        if (calcAvgGrowthRate.HasValue && calcEpsTtm.HasValue)
        {
            fairPrice = Math.Round(calcAvgGrowthRate.Value * calcEpsTtm.Value, 2);
        }

        double? peg = null;
        if (calcAvgGrowthRate.HasValue && peTtm.HasValue && calcAvgGrowthRate.Value > 0)
        {
            peg = Math.Round(peTtm.Value / calcAvgGrowthRate.Value, 2);
            if (peg < 0.01)
            {
                peg = 0;
            }
        }
        else if (calcAvgGrowthRate.HasValue && calcAvgGrowthRate.Value == 0)
        {
            peg = 0;
        }

        var explanationText = BuildExplanationText(calcAvgGrowthRate, calcEpsTtm, fairPrice, peTtm);
        var resultPercent = CalculateResultPercent(price, fairPrice);
        var resultLabel = resultPercent > 0 ? "Undervalued" : "Overvalued";

        return new ValuationDto
        {
            FairPrice = fairPrice,
            ResultPercent = resultPercent,
            ResultLabel = resultLabel,
            Formula = explanationText,
            Explanation = string.Empty,
            NetProfitHistory = netProfitHistory,
            AvgGrowth = averageGrowth,
            Peg = peg,
        };
    }

    private static string BuildExplanationText(double? growthRate, double? eps, double? fairPrice, double? peTtm)
    {
        if (growthRate.HasValue && eps.HasValue && fairPrice.HasValue && peTtm.HasValue)
        {
            return $"{Math.Round(growthRate.Value, 2)} x {Math.Round(eps.Value, 2)} = {Math.Round(fairPrice.Value, 2)}";
        }

        if (growthRate.HasValue && !eps.HasValue)
        {
            return $"{Math.Round(growthRate.Value, 2)} x N/A = N/A";
        }

        if (!growthRate.HasValue && eps.HasValue)
        {
            return $"N/A x {Math.Round(eps.Value, 2)} = N/A";
        }

        return "N/A x N/A = N/A";
    }

    private static double CalculateResultPercent(double price, double? fairPrice)
    {
        if (price <= 0 || !fairPrice.HasValue)
        {
            return 0;
        }

        return Math.Round(((fairPrice.Value - price) / price) * 100, 2);
    }

    public async Task<bool> AddOrUpdateNetIncomeAsync(string exchange, string ticker, int year, double value)
    {
        var assetDto = await _repository.GetAssetDataAsync(exchange, ticker, "en");
        if (assetDto == null) return false;

        await _repository.UpsertNetIncomeAsync(assetDto.Id, year, value);
        return true;
    }

    public async Task<bool> AddOrUpdateFreeCashFlowAsync(string exchange, string ticker, int year, double value)
    {
        var assetDto = await _repository.GetAssetDataAsync(exchange, ticker, "en");
        if (assetDto == null) return false;

        await _repository.UpsertFreeCashFlowAsync(assetDto.Id, year, value);
        return true;
    }

    public async Task<bool> AddOrUpdatePriceEarningsAsync(string exchange, string ticker, int year, double value)
    {
        var assetDto = await _repository.GetAssetDataAsync(exchange, ticker, "en");
        if (assetDto == null) return false;

        await _repository.UpsertPriceEarningsAsync(assetDto.Id, year, value);
        return true;
    }
    
}
