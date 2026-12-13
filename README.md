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

## Canonical TradingLookup Reference URLs

Direct links to verified TradingLookup open datasets, calculators, and machine documentation:

| Surface | Canonical URL | Scope |
| --- | --- | --- |
| Open Data Catalog | https://tradinglookup.com/data/ | CC BY 4.0 CSV, JSON, and Frictionless datasets with source receipts |
| Global Markets Hub | https://tradinglookup.com/markets/ | Live market sessions, exchange schedules, and trading hours overview |
| Economic Calendar | https://tradinglookup.com/economic-calendar/ | Scheduled central bank policy decisions and macro releases |
| CFD Loss-Rate Disclosures | https://tradinglookup.com/brokers/cfd-loss-rates/ | Regulator-mandated retail CFD account loss rates from provider disclosures |
| Prop Firm Tools | https://tradinglookup.com/prop-firms/tools/ | Prop firm drawdown, cost-per-payout, and pass-probability calculators |
| MCP Server | https://tradinglookup.com/mcp | Read-only Streamable HTTP Model Context Protocol endpoint (JSON-RPC 2.0) |
| UK Crypto Licence Tracker | https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/ | FCA cryptoasset register status and Warning List records |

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
