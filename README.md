# TradingLookup.Client

Read-only .NET client for [TradingLookup](https://tradinglookup.com/data/) open financial datasets published under CC BY 4.0. Multi-targeted for `.NET 8` (`net8.0`) and `.NET Standard 2.0` (`netstandard2.0`) for direct use in NinjaTrader 8, cTrader cBots, QuantConnect LEAN algorithms, and ASP.NET Core services.

- No API key or account required.
- Accepts an injected `HttpClient` for `IHttpClientFactory` dependency injection and deterministic testing.
- Typed async methods for prop firms, retail CFD loss rates, economic calendar releases, global market hours, and UK FCA cryptoasset register records.

## Installation

```bash
dotnet add package TradingLookup.Client
```

## Quickstart

```csharp
using System;
using System.Net.Http;
using System.Threading.Tasks;
using TradingLookup.Client;

using var httpClient = new HttpClient();
using var client = new TradingLookupClient(httpClient);

// 1. Prop firms and evaluation plans (futures, forex, or crypto)
var propFirms = await client.GetPropFirmsAsync(market: "futures", accountSizeUsd: 50000);
Console.WriteLine($"Matched {propFirms.Plans.Count} futures plans.");

// 2. Retail CFD loss rates (always includes the FCA COBS 22.5 risk warning)
var cfd = await client.GetCfdLossRatesAsync(regulator: "FCA");
Console.WriteLine(cfd.RiskWarning);

// 3. Scheduled central bank and macroeconomic releases
var calendar = await client.GetEconomicCalendarAsync(currency: "USD", impact: "high", limit: 10);

// 4. Global stock exchange hours and holiday schedules
var nyse = await client.GetMarketHoursAsync(exchange: "NYSE");

// 5. UK FCA cryptoasset register tracker
var ukCrypto = await client.GetUkCryptoLicenceTrackerAsync(statusCode: "registered");
Console.WriteLine($"{ukCrypto.Summary.FcaRegistered} of {ukCrypto.Summary.Count} platforms on the FCA register.");
```

## NinjaTrader, cTrader, and QuantConnect Integration

Because `TradingLookup.Client` targets `netstandard2.0` alongside `net8.0`, strategies running inside NinjaTrader 8, cTrader Automate, or QuantConnect LEAN can query scheduled high-impact news blackouts and exchange holiday schedules at initialization without managing API keys:

```csharp
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TradingLookup.Client;
using TradingLookup.Client.Models;

public sealed class MacroBlackoutGuard
{
    private static readonly HttpClient SharedHttp = new HttpClient();
    private readonly TradingLookupClient _client = new TradingLookupClient(SharedHttp);
    private List<EconomicRelease> _highImpactUsd = new List<EconomicRelease>();

    // Call once during OnStateChange (NinjaTrader), OnStart (cTrader), or Initialize (QuantConnect)
    public async Task RefreshCalendarAsync(string fromIsoDate)
    {
        var dataset = await _client.GetEconomicCalendarAsync(
            currency: "USD",
            impact: "high",
            fromDate: fromIsoDate);

        _highImpactUsd = dataset.Releases;
    }

    public bool IsWithinNewsWindow(DateTime utcNow, TimeSpan buffer)
    {
        foreach (var release in _highImpactUsd)
        {
            if (DateTime.TryParse(release.DatetimeUtc, out var releaseUtc)
                && Math.Abs((utcNow - releaseUtc.ToUniversalTime()).TotalMinutes) <= buffer.TotalMinutes)
            {
                return true;
            }
        }

        return false;
    }
}
```

## Datasets and Endpoints

| Method | Live Endpoint | Canonical Reference Page |
| --- | --- | --- |
| `GetCatalogAsync()` | `https://tradinglookup.com/data/catalog.json` | https://tradinglookup.com/data/ |
| `GetPropFirmsAsync(market)` | `https://tradinglookup.com/data/agent/prop-plans/{market}.json` | https://tradinglookup.com/prop-firms/ |
| `GetCfdLossRatesAsync()` | `https://tradinglookup.com/data/agent/cfd-loss-rates.json` | https://tradinglookup.com/brokers/cfd-loss-rates/ |
| `GetEconomicCalendarAsync()` | `https://tradinglookup.com/data/agent/economic-releases.json` | https://tradinglookup.com/economic-calendar/ |
| `GetMarketHoursAsync()` | `https://tradinglookup.com/data/market-hours.json` | https://tradinglookup.com/market-hours/ |
| `GetUkCryptoLicenceTrackerAsync()` | `https://tradinglookup.com/data/crypto-licence-uk-summary.json` and `https://tradinglookup.com/data/crypto-licence-uk.csv` | https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/ |

## Canonical Study & Research Hubs

Direct links to verified TradingLookup studies, open datasets, calculators, and machine documentation:

| Study / Hub | Canonical URL | Scope |
| --- | --- | --- |
| Pass Probability Study | https://tradinglookup.com/prop-firms/pass-probability-study/ | 44.4M-path Monte Carlo pass and first-payout cost benchmarks |
| Retail CFD Loss Rates | https://tradinglookup.com/brokers/cfd-loss-rates/ | UK FCA and EU ESMA retail CFD account loss-rate disclosures (2018-2026) |
| State of Retail CFD Losses | https://tradinglookup.com/data/state-of-retail-cfd-losses/ | Longitudinal analysis of retail CFD investor loss persistence |
| Prop Firm Fine Print Index | https://tradinglookup.com/prop-firms/fine-print-index/ | Mechanical 16-term disclosure score and contract-clause audit |
| Prop Firm Payout Proof & Rules | https://tradinglookup.com/prop-firms/payout-proof/ | [Payout proof](https://tradinglookup.com/prop-firms/payout-proof/), [payout rules](https://tradinglookup.com/prop-firms/payout-rules/), and [pass/payout rates](https://tradinglookup.com/prop-firms/pass-and-payout-rates/) |
| Prop Firm Closures & Changes | https://tradinglookup.com/prop-firms/closures-register/ | [Closures register](https://tradinglookup.com/prop-firms/closures-register/) and [rule/fee changelog](https://tradinglookup.com/prop-firms/changes/) |
| Prop Firm Ledgers | https://tradinglookup.com/prop-firms/us-futures/ | [US Futures](https://tradinglookup.com/prop-firms/us-futures/), [Forex](https://tradinglookup.com/prop-firms/forex/), and [Crypto](https://tradinglookup.com/prop-firms/crypto/) prop firms |
| State of Prop Firms & Price Index | https://tradinglookup.com/data/state-of-prop-firms/ | [State of Prop Firms](https://tradinglookup.com/data/state-of-prop-firms/) and [Price Index (2026-12)](https://tradinglookup.com/data/prop-firm-price-index/2026-12/) |
| UK FCA Crypto License Tracker | https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/ | FCA cryptoasset register status, [availability](https://tradinglookup.com/crypto-exchanges/availability/), [spot fees](https://tradinglookup.com/crypto-exchanges/fees/), and [perps](https://tradinglookup.com/crypto-exchanges/perps/) |
| Economic Calendar & Market Hours | https://tradinglookup.com/economic-calendar/ | [Central bank/macro calendar](https://tradinglookup.com/economic-calendar/), [market hours](https://tradinglookup.com/market-hours/), and [holidays](https://tradinglookup.com/market-hours/holidays/) |
| Interactive Calculators & Journals | https://tradinglookup.com/prop-firms/tools/true-cost-calculator/ | [True Cost](https://tradinglookup.com/prop-firms/tools/true-cost-calculator/), [Drawdown](https://tradinglookup.com/prop-firms/tools/drawdown-calculator/), [Consistency Rule](https://tradinglookup.com/prop-firms/tools/consistency-rule-calculator/), [Fee Curve](https://tradinglookup.com/trading-tools/fee-curve-calculator/), and [Trading Journals](https://tradinglookup.com/trading-tools/trading-journals/) |
| Open Data Catalog & MCP Server | https://tradinglookup.com/data/ | CC BY 4.0 datasets and read-only Streamable HTTP MCP endpoint (https://tradinglookup.com/mcp) |

## Build and Test

```bash
dotnet build TradingLookup.Client.sln
dotnet test TradingLookup.Client.sln
```

## CFD Risk Warning (FCA COBS 22.5)

Whenever you display or redistribute retail CFD loss-rate figures from TradingLookup, include the FCA COBS 22.5 risk warning verbatim:

> CFDs are complex instruments and come with a high risk of losing money rapidly due to leverage.

## License and Data Attribution

- **Package code:** MIT License (see [LICENSE](LICENSE)).
- **Data:** Creative Commons Attribution 4.0 International ([CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)). When publishing or redistributing figures from TradingLookup, credit **TradingLookup** and link to the canonical dataset page (such as https://tradinglookup.com/data/).

Reference data only, not financial or trading advice. Every figure reflects what each firm or official body published on the check date shown.
