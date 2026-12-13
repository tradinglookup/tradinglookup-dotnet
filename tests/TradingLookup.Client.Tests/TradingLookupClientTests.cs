using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TradingLookup.Client.Models;
using Xunit;

namespace TradingLookup.Client.Tests
{
    public sealed class TradingLookupClientTests
    {
        private sealed class StubHttpMessageHandler : HttpMessageHandler
        {
            private readonly Dictionary<string, Func<HttpResponseMessage>> _routes =
                new Dictionary<string, Func<HttpResponseMessage>>(StringComparer.OrdinalIgnoreCase);

            public void Register(string url, HttpStatusCode statusCode, string body, string contentType = "application/json")
            {
                _routes[url] = () => new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent(body, Encoding.UTF8, contentType),
                };
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                string key = request.RequestUri?.ToString() ?? string.Empty;
                if (_routes.TryGetValue(key, out Func<HttpResponseMessage>? factory))
                {
                    return Task.FromResult(factory());
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
                {
                    Content = new StringContent($"Unregistered URL: {key}", Encoding.UTF8, "text/plain"),
                });
            }
        }

        [Fact]
        public async Task GetPropFirmsAsync_FiltersByFirmAndAccountSize()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register(
                "https://tradinglookup.com/data/agent/prop-plans/futures.json",
                HttpStatusCode.OK,
                """
                {
                  "market": "futures",
                  "updated": "2026-12-08",
                  "licence": "CC BY 4.0",
                  "firms": {
                    "alpha-futures": {
                      "slug": "alpha-futures",
                      "name": "Alpha Futures",
                      "market": "futures",
                      "platforms": ["NinjaTrader", "Tradovate"]
                    },
                    "ftmo-futures": {
                      "slug": "ftmo-futures",
                      "name": "FTMO Futures",
                      "market": "futures"
                    }
                  },
                  "plans": [
                    {
                      "firm": "alpha-futures",
                      "plan": "Standard 50K",
                      "account_size_usd": 50000,
                      "price_usd": 99,
                      "activation_fee_usd": 0,
                      "cost_to_funded_usd": 99
                    },
                    {
                      "firm": "alpha-futures",
                      "plan": "Standard 100K",
                      "account_size_usd": 100000,
                      "price_usd": 199,
                      "activation_fee_usd": 0,
                      "cost_to_funded_usd": 199
                    }
                  ]
                }
                """);

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            PropFirmsDataset dataset = await client.GetPropFirmsAsync("futures", firm: "alpha", accountSizeUsd: 50000);

            Assert.Equal("futures", dataset.Market);
            Assert.Single(dataset.Firms);
            Assert.Single(dataset.Plans);
            Assert.Equal("Standard 50K", dataset.Plans[0].Plan);
            Assert.Equal(99m, dataset.Plans[0].CostToFundedUsd);
        }

        [Fact]
        public async Task GetPropFirmsAsync_RejectsInvalidMarket()
        {
            using var httpClient = new HttpClient(new StubHttpMessageHandler());
            using var client = new TradingLookupClient(httpClient);

            await Assert.ThrowsAsync<ArgumentException>(() => client.GetPropFirmsAsync("options"));
        }

        [Fact]
        public async Task GetCfdLossRatesAsync_PreservesRiskWarningAndFilters()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register(
                "https://tradinglookup.com/data/agent/cfd-loss-rates.json",
                HttpStatusCode.OK,
                """
                {
                  "risk_warning": "CFDs are complex instruments and come with a high risk of losing money rapidly due to leverage",
                  "updated": "2026-10-13",
                  "source_page": "https://tradinglookup.com/brokers/cfd-loss-rates/",
                  "count": 2,
                  "brokers": [
                    {
                      "broker": "IG",
                      "slug": "ig",
                      "loss_pct": 70,
                      "legal_entity": "IG Markets Ltd",
                      "entity_confirmed": true,
                      "regulator": "FCA"
                    },
                    {
                      "broker": "eToro",
                      "slug": "etoro",
                      "loss_pct": 51,
                      "legal_entity": "eToro Ltd",
                      "entity_confirmed": false,
                      "regulator": "CySEC"
                    }
                  ]
                }
                """);

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            CfdLossRatesDataset dataset = await client.GetCfdLossRatesAsync(regulator: "FCA");

            Assert.Equal(TradingLookupClient.CfdRiskWarning, dataset.RiskWarning);
            Assert.Equal(1, dataset.Count);
            Assert.Equal("ig", dataset.Brokers[0].Slug);
            Assert.Equal(70m, dataset.Brokers[0].LossPct);
        }

        [Fact]
        public async Task GetEconomicCalendarAsync_FiltersAndLimits()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register(
                "https://tradinglookup.com/data/agent/economic-releases.json",
                HttpStatusCode.OK,
                """
                {
                  "updated": "2026-12-08",
                  "count": 2,
                  "releases": [
                    {
                      "event_id": "fomc-2026-12-16",
                      "date": "2026-12-16",
                      "time_local": "14:00",
                      "tz": "America/New_York",
                      "datetime_utc": "2026-12-16T19:00Z",
                      "event_slug": "fomc",
                      "event_name": "FOMC interest rate decision",
                      "agency": "Federal Reserve",
                      "currency": "USD",
                      "impact": "high"
                    },
                    {
                      "event_id": "ecb-2026-12-17",
                      "date": "2026-12-17",
                      "event_slug": "ecb",
                      "event_name": "ECB rate decision",
                      "currency": "EUR",
                      "impact": "high"
                    }
                  ]
                }
                """);

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            EconomicCalendarDataset dataset = await client.GetEconomicCalendarAsync(
                currency: "USD",
                impact: "high",
                eventQuery: "fomc",
                fromDate: "2026-12-01",
                limit: 5);

            Assert.Equal(1, dataset.Count);
            Assert.Equal("fomc-2026-12-16", dataset.Releases[0].EventId);
        }

        [Fact]
        public async Task GetMarketHoursAsync_FiltersByExchange()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register(
                "https://tradinglookup.com/data/market-hours.json",
                HttpStatusCode.OK,
                """
                {
                  "as_of": "2026-12-01",
                  "exchanges": [
                    {
                      "slug": "nyse",
                      "name": "New York Stock Exchange",
                      "short": "NYSE",
                      "country": "US",
                      "tz": "America/New_York",
                      "sessions": [
                        { "name": "Core trading session", "open": "09:30", "close": "16:00" }
                      ],
                      "holidays": [
                        { "date": "2026-12-25", "name": "Christmas Day" }
                      ]
                    },
                    {
                      "slug": "lse",
                      "name": "London Stock Exchange",
                      "short": "LSE",
                      "country": "GB",
                      "tz": "Europe/London",
                      "sessions": [],
                      "holidays": []
                    }
                  ]
                }
                """);

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            MarketHoursDataset dataset = await client.GetMarketHoursAsync("NYSE");

            Assert.Equal("2026-12-01", dataset.AsOf);
            Assert.Single(dataset.Exchanges);
            Assert.Equal("nyse", dataset.Exchanges[0].Slug);
            Assert.Equal("09:30", dataset.Exchanges[0].Sessions[0].Open);
        }

        [Fact]
        public async Task GetUkCryptoLicenceTrackerAsync_CombinesSummaryAndCsv()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register(
                "https://tradinglookup.com/data/crypto-licence-uk-summary.json",
                HttpStatusCode.OK,
                """
                {
                  "title": "UK Crypto Licence Tracker",
                  "as_of": "2026-12-08",
                  "count": 54,
                  "fca_registered": 26,
                  "not_on_fca_register": 28,
                  "fca_warning_list": 8,
                  "licence": "CC BY 4.0"
                }
                """);

            string csv = string.Join("\n", new[]
            {
                "\uFEFFfirm_slug,firm_name,platform_type,tracker_label,tracker_label_code,fca_mlr_status,fca_mlr_entity,fca_frn,fca_register_url,fca_warning,fca_warning_url,approver,checked_at",
                "coinbase,Coinbase,exchange,\"On the FCA cryptoasset register (MLRs)\",registered,registered,\"CB Payments Ltd\",900635,https://register.fca.org.uk/s/firm?id=001b000003O1uMmAAJ,none_found,,,2026-12-08",
                "other-venue,Other Venue,exchange,Not on the FCA register,not_registered,not_registered,,,,none_found,,,2026-12-08",
            });

            handler.Register(
                "https://tradinglookup.com/data/crypto-licence-uk.csv",
                HttpStatusCode.OK,
                csv,
                "text/csv");

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            UkCryptoLicenceDataset dataset = await client.GetUkCryptoLicenceTrackerAsync(
                firm: "coinbase",
                statusCode: "registered");

            Assert.Equal(54, dataset.Summary.Count);
            Assert.Equal(26, dataset.Summary.FcaRegistered);
            Assert.Single(dataset.Records);
            Assert.Equal("900635", dataset.Records[0].FcaFrn);
            Assert.Equal("CB Payments Ltd", dataset.Records[0].FcaMlrEntity);
        }

        [Fact]
        public async Task ThrowsTradingLookupException_OnHttpError()
        {
            var handler = new StubHttpMessageHandler();
            handler.Register("https://tradinglookup.com/data/catalog.json", HttpStatusCode.ServiceUnavailable, "unavailable", "text/plain");

            using var httpClient = new HttpClient(handler);
            using var client = new TradingLookupClient(httpClient);

            TradingLookupException ex = await Assert.ThrowsAsync<TradingLookupException>(() => client.GetCatalogAsync());
            Assert.Equal(HttpStatusCode.ServiceUnavailable, ex.StatusCode);
        }
    }
}
