using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TradingLookup.Client.Internal;
using TradingLookup.Client.Models;

namespace TradingLookup.Client
{
    /// <summary>
    /// Async, read-only client for TradingLookup CC BY 4.0 open financial datasets.
    /// Designed for dependency injection, NinjaTrader 8, cTrader, and QuantConnect C# integrations.
    /// <para>Open data catalog: https://tradinglookup.com/data/</para>
    /// <para>Model Context Protocol server: https://tradinglookup.com/mcp</para>
    /// </summary>
    public sealed class TradingLookupClient : IDisposable
    {
        /// <summary>Default production base URL for TradingLookup public datasets.</summary>
        public const string DefaultBaseUrl = "https://tradinglookup.com";

        /// <summary>Creative Commons Attribution 4.0 International license URL.</summary>
        public const string CcBy40LicenseUrl = "https://creativecommons.org/licenses/by/4.0/";

        /// <summary>Mandatory verbatim FCA COBS 22.5 retail CFD risk warning.</summary>
        public const string CfdRiskWarning =
            "CFDs are complex instruments and come with a high risk of losing money rapidly due to leverage.";

        private const string CfdWarningPrefix =
            "CFDs are complex instruments and come with a high risk of losing money rapidly due to leverage";

        private static readonly HashSet<string> SupportedPropMarkets = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "futures",
            "forex",
            "crypto",
        };

        private static readonly Regex IsoDateRegex = new Regex(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.Compiled);

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };

        private readonly HttpClient _httpClient;
        private readonly bool _ownsHttpClient;
        private readonly string _baseUrl;
        private readonly string _userAgent;

        /// <summary>
        /// Initializes a new <see cref="TradingLookupClient"/> with an optional injected <see cref="HttpClient"/>.
        /// </summary>
        /// <param name="httpClient">Optional externally managed <see cref="HttpClient"/> (not disposed by this instance).</param>
        /// <param name="baseUrl">Optional base URL override. Defaults to <c>https://tradinglookup.com</c>.</param>
        /// <param name="userAgent">Optional User-Agent header value.</param>
        public TradingLookupClient(
            HttpClient? httpClient = null,
            string baseUrl = DefaultBaseUrl,
            string? userAgent = null)
        {
            if (baseUrl == null || string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new ArgumentException("Base URL must be a non-empty string.", nameof(baseUrl));
            }

            _baseUrl = baseUrl.Trim().TrimEnd('/');
            _ownsHttpClient = httpClient == null;
            _httpClient = httpClient ?? new HttpClient();
            _userAgent = userAgent != null && !string.IsNullOrWhiteSpace(userAgent)
                ? userAgent.Trim()
                : "tradinglookup-dotnet/0.1.0";
        }

        /// <summary>
        /// Fetches the master CC BY 4.0 open data catalog from <c>/data/catalog.json</c>.
        /// Canonical page: https://tradinglookup.com/data/
        /// </summary>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The parsed <see cref="DataCatalog"/>.</returns>
        public Task<DataCatalog> GetCatalogAsync(CancellationToken cancellationToken = default)
        {
            return GetJsonAsync<DataCatalog>("/data/catalog.json", cancellationToken);
        }

        /// <summary>
        /// Fetches prop firm rules and plans from <c>/data/agent/prop-plans/{market}.json</c>.
        /// Canonical pages: https://tradinglookup.com/prop-firms/ and https://tradinglookup.com/prop-firms/tools/
        /// </summary>
        /// <param name="market">Market segment: <c>futures</c>, <c>forex</c>, or <c>crypto</c>.</param>
        /// <param name="firm">Optional firm slug or name substring filter.</param>
        /// <param name="accountSizeUsd">Optional account size filter in USD (for example 50000).</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The filtered <see cref="PropFirmsDataset"/>.</returns>
        public async Task<PropFirmsDataset> GetPropFirmsAsync(
            string market = "futures",
            string? firm = null,
            int? accountSizeUsd = null,
            CancellationToken cancellationToken = default)
        {
            string normalizedMarket = (market ?? string.Empty).Trim().ToLowerInvariant();
            if (!SupportedPropMarkets.Contains(normalizedMarket))
            {
                throw new ArgumentException(
                    $"Unsupported prop market \"{market}\". Expected one of: futures, forex, crypto.",
                    nameof(market));
            }

            PropFirmsDataset dataset = await GetJsonAsync<PropFirmsDataset>(
                $"/data/agent/prop-plans/{normalizedMarket}.json",
                cancellationToken).ConfigureAwait(false);

            dataset.Market = normalizedMarket;
            dataset.CanonicalUrl = normalizedMarket == "futures"
                ? $"{_baseUrl}/prop-firms/"
                : $"{_baseUrl}/prop-firms/{normalizedMarket}/";

            if (string.IsNullOrWhiteSpace(dataset.License))
            {
                dataset.License = CcBy40LicenseUrl;
            }

            if (!string.IsNullOrWhiteSpace(firm))
            {
                string needle = Normalize(firm);
                var matchedFirms = new Dictionary<string, PropFirmRecord>(StringComparer.OrdinalIgnoreCase);
                foreach (KeyValuePair<string, PropFirmRecord> kv in dataset.Firms)
                {
                    if (ContainsNormalized(kv.Value.Slug, needle) || ContainsNormalized(kv.Value.Name, needle))
                    {
                        matchedFirms[kv.Key] = kv.Value;
                    }
                }

                dataset.Firms = matchedFirms;

                var filteredPlans = new List<PropPlanRecord>();
                foreach (PropPlanRecord plan in dataset.Plans)
                {
                    if (matchedFirms.ContainsKey(plan.Firm))
                    {
                        filteredPlans.Add(plan);
                    }
                }

                dataset.Plans = filteredPlans;
            }

            if (accountSizeUsd.HasValue)
            {
                var sizedPlans = new List<PropPlanRecord>();
                foreach (PropPlanRecord plan in dataset.Plans)
                {
                    if (plan.AccountSizeUsd == accountSizeUsd.Value)
                    {
                        sizedPlans.Add(plan);
                    }
                }

                dataset.Plans = sizedPlans;
            }

            return dataset;
        }

        /// <summary>
        /// Fetches retail CFD account loss rates from <c>/data/agent/cfd-loss-rates.json</c>.
        /// Always populates <see cref="CfdLossRatesDataset.RiskWarning"/> with the verbatim FCA COBS 22.5 warning.
        /// Canonical page: https://tradinglookup.com/brokers/cfd-loss-rates/
        /// </summary>
        /// <param name="broker">Optional broker slug, brand name, or legal entity filter.</param>
        /// <param name="regulator">Optional regulator filter (for example <c>FCA</c> or <c>CySEC</c>).</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The filtered <see cref="CfdLossRatesDataset"/>.</returns>
        public async Task<CfdLossRatesDataset> GetCfdLossRatesAsync(
            string? broker = null,
            string? regulator = null,
            CancellationToken cancellationToken = default)
        {
            CfdLossRatesDataset dataset = await GetJsonAsync<CfdLossRatesDataset>(
                "/data/agent/cfd-loss-rates.json",
                cancellationToken).ConfigureAwait(false);

            List<CfdBrokerLossRate> brokers = dataset.Brokers ?? new List<CfdBrokerLossRate>();

            if (!string.IsNullOrWhiteSpace(broker))
            {
                string needle = Normalize(broker);
                var matched = new List<CfdBrokerLossRate>();
                foreach (CfdBrokerLossRate item in brokers)
                {
                    if (ContainsNormalized(item.Broker, needle)
                        || ContainsNormalized(item.Slug, needle)
                        || ContainsNormalized(item.LegalEntity, needle))
                    {
                        matched.Add(item);
                    }
                }

                brokers = matched;
            }

            if (!string.IsNullOrWhiteSpace(regulator))
            {
                string regNeedle = Normalize(regulator);
                var matched = new List<CfdBrokerLossRate>();
                foreach (CfdBrokerLossRate item in brokers)
                {
                    if (ContainsNormalized(item.Regulator, regNeedle))
                    {
                        matched.Add(item);
                    }
                }

                brokers = matched;
            }

            dataset.Brokers = brokers;
            dataset.Count = brokers.Count;
            dataset.RiskWarning = EnsureCfdWarning(dataset.RiskWarning);
            if (string.IsNullOrWhiteSpace(dataset.SourcePage))
            {
                dataset.SourcePage = $"{_baseUrl}/brokers/cfd-loss-rates/";
            }

            if (string.IsNullOrWhiteSpace(dataset.License))
            {
                dataset.License = CcBy40LicenseUrl;
            }

            return dataset;
        }

        /// <summary>
        /// Fetches scheduled central bank and macroeconomic releases from <c>/data/agent/economic-releases.json</c>.
        /// Canonical page: https://tradinglookup.com/economic-calendar/
        /// </summary>
        /// <param name="currency">Optional currency filter (such as <c>USD</c>, <c>EUR</c>, or <c>GBP</c>).</param>
        /// <param name="impact">Optional impact filter (<c>high</c>, <c>medium</c>, or <c>low</c>).</param>
        /// <param name="eventQuery">Optional event slug, name, or agency substring filter (such as <c>fomc</c> or <c>cpi</c>).</param>
        /// <param name="fromDate">Optional inclusive start date in YYYY-MM-DD format.</param>
        /// <param name="limit">Optional maximum number of releases to return.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The filtered <see cref="EconomicCalendarDataset"/>.</returns>
        public async Task<EconomicCalendarDataset> GetEconomicCalendarAsync(
            string? currency = null,
            string? impact = null,
            string? eventQuery = null,
            string? fromDate = null,
            int? limit = null,
            CancellationToken cancellationToken = default)
        {
            if (fromDate != null && !IsoDateRegex.IsMatch(fromDate))
            {
                throw new ArgumentException("fromDate must use YYYY-MM-DD format.", nameof(fromDate));
            }

            if (limit.HasValue && limit.Value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(limit), "limit must be at least 1.");
            }

            EconomicCalendarDataset dataset = await GetJsonAsync<EconomicCalendarDataset>(
                "/data/agent/economic-releases.json",
                cancellationToken).ConfigureAwait(false);

            List<EconomicRelease> releases = dataset.Releases ?? new List<EconomicRelease>();

            if (currency != null && !string.IsNullOrWhiteSpace(currency))
            {
                string cur = currency.Trim().ToUpperInvariant();
                var matched = new List<EconomicRelease>();
                foreach (EconomicRelease item in releases)
                {
                    if (string.Equals(item.Currency, cur, StringComparison.OrdinalIgnoreCase))
                    {
                        matched.Add(item);
                    }
                }

                releases = matched;
            }

            if (impact != null && !string.IsNullOrWhiteSpace(impact))
            {
                string imp = impact.Trim().ToLowerInvariant();
                var matched = new List<EconomicRelease>();
                foreach (EconomicRelease item in releases)
                {
                    if (string.Equals(item.Impact, imp, StringComparison.OrdinalIgnoreCase))
                    {
                        matched.Add(item);
                    }
                }

                releases = matched;
            }

            if (!string.IsNullOrWhiteSpace(eventQuery))
            {
                string evt = Normalize(eventQuery);
                var matched = new List<EconomicRelease>();
                foreach (EconomicRelease item in releases)
                {
                    if (ContainsNormalized(item.EventSlug, evt)
                        || ContainsNormalized(item.EventName, evt)
                        || ContainsNormalized(item.ShortName, evt)
                        || ContainsNormalized(item.Agency, evt))
                    {
                        matched.Add(item);
                    }
                }

                releases = matched;
            }

            if (fromDate != null)
            {
                var matched = new List<EconomicRelease>();
                foreach (EconomicRelease item in releases)
                {
                    if (string.IsNullOrEmpty(item.Date) || string.CompareOrdinal(item.Date, fromDate) >= 0)
                    {
                        matched.Add(item);
                    }
                }

                releases = matched;
            }

            if (limit.HasValue && releases.Count > limit.Value)
            {
                releases = releases.GetRange(0, limit.Value);
            }

            dataset.Releases = releases;
            dataset.Count = releases.Count;
            if (string.IsNullOrWhiteSpace(dataset.SourcePage))
            {
                dataset.SourcePage = $"{_baseUrl}/economic-calendar/";
            }

            if (string.IsNullOrWhiteSpace(dataset.License))
            {
                dataset.License = CcBy40LicenseUrl;
            }

            return dataset;
        }

        /// <summary>
        /// Fetches global stock exchange trading hours and holidays from <c>/data/market-hours.json</c>.
        /// Canonical pages: https://tradinglookup.com/markets/ and https://tradinglookup.com/market-hours/
        /// </summary>
        /// <param name="exchange">Optional exchange slug, short name, full name, or country code filter.</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The filtered <see cref="MarketHoursDataset"/>.</returns>
        public async Task<MarketHoursDataset> GetMarketHoursAsync(
            string? exchange = null,
            CancellationToken cancellationToken = default)
        {
            MarketHoursDataset dataset = await GetJsonAsync<MarketHoursDataset>(
                "/data/market-hours.json",
                cancellationToken).ConfigureAwait(false);

            List<ExchangeSchedule> exchanges = dataset.Exchanges ?? new List<ExchangeSchedule>();
            if (!string.IsNullOrWhiteSpace(exchange))
            {
                string needle = Normalize(exchange);
                var matched = new List<ExchangeSchedule>();
                foreach (ExchangeSchedule item in exchanges)
                {
                    if (ContainsNormalized(item.Slug, needle)
                        || ContainsNormalized(item.ShortName, needle)
                        || ContainsNormalized(item.Name, needle)
                        || ContainsNormalized(item.Country, needle))
                    {
                        matched.Add(item);
                    }
                }

                exchanges = matched;
            }

            dataset.Exchanges = exchanges;
            dataset.CanonicalUrl = $"{_baseUrl}/market-hours/";
            dataset.License = CcBy40LicenseUrl;
            return dataset;
        }

        /// <summary>
        /// Fetches UK FCA cryptoasset register summary and per-firm records from
        /// <c>/data/crypto-licence-uk-summary.json</c> and <c>/data/crypto-licence-uk.csv</c>.
        /// Canonical page: https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/
        /// </summary>
        /// <param name="firm">Optional platform slug, display name, or FCA legal entity filter.</param>
        /// <param name="statusCode">Optional tracker status code filter (for example <c>registered</c> or <c>warning</c>).</param>
        /// <param name="cancellationToken">Optional cancellation token.</param>
        /// <returns>The combined <see cref="UkCryptoLicenceDataset"/>.</returns>
        public async Task<UkCryptoLicenceDataset> GetUkCryptoLicenceTrackerAsync(
            string? firm = null,
            string? statusCode = null,
            CancellationToken cancellationToken = default)
        {
            UkCryptoLicenceSummary summary = await GetJsonAsync<UkCryptoLicenceSummary>(
                "/data/crypto-licence-uk-summary.json",
                cancellationToken).ConfigureAwait(false);

            string csvText = await GetTextAsync(
                "/data/crypto-licence-uk.csv",
                "text/csv, text/plain;q=0.9",
                cancellationToken).ConfigureAwait(false);

            List<Dictionary<string, string>> rows = CsvParser.ParseWithHeaders(csvText);
            var records = new List<UkCryptoLicenceRecord>(rows.Count);
            foreach (Dictionary<string, string> row in rows)
            {
                records.Add(new UkCryptoLicenceRecord
                {
                    FirmSlug = ReadColumn(row, "firm_slug"),
                    FirmName = ReadColumn(row, "firm_name"),
                    PlatformType = ReadColumn(row, "platform_type"),
                    TrackerLabel = ReadColumn(row, "tracker_label"),
                    TrackerLabelCode = ReadColumn(row, "tracker_label_code"),
                    FcaMlrStatus = ReadColumn(row, "fca_mlr_status"),
                    FcaMlrEntity = ReadColumn(row, "fca_mlr_entity"),
                    FcaFrn = ReadColumn(row, "fca_frn"),
                    FcaRegisterUrl = ReadColumn(row, "fca_register_url"),
                    FcaWarning = ReadColumn(row, "fca_warning"),
                    FcaWarningUrl = ReadColumn(row, "fca_warning_url"),
                    Approver = ReadColumn(row, "approver"),
                    CheckedAt = ReadColumn(row, "checked_at"),
                });
            }

            if (!string.IsNullOrWhiteSpace(firm))
            {
                string needle = Normalize(firm);
                var matched = new List<UkCryptoLicenceRecord>();
                foreach (UkCryptoLicenceRecord item in records)
                {
                    if (ContainsNormalized(item.FirmSlug, needle)
                        || ContainsNormalized(item.FirmName, needle)
                        || ContainsNormalized(item.FcaMlrEntity, needle))
                    {
                        matched.Add(item);
                    }
                }

                records = matched;
            }

            if (statusCode != null && !string.IsNullOrWhiteSpace(statusCode))
            {
                string code = statusCode.Trim().ToLowerInvariant();
                var matched = new List<UkCryptoLicenceRecord>();
                foreach (UkCryptoLicenceRecord item in records)
                {
                    if (string.Equals(item.TrackerLabelCode, code, StringComparison.OrdinalIgnoreCase))
                    {
                        matched.Add(item);
                    }
                }

                records = matched;
            }

            string resolvedLicense = summary.License != null && !string.IsNullOrWhiteSpace(summary.License)
                ? summary.License
                : CcBy40LicenseUrl;

            return new UkCryptoLicenceDataset
            {
                Summary = summary,
                CanonicalUrl = $"{_baseUrl}/crypto-exchanges/uk-licence-tracker/",
                License = resolvedLicense,
                Records = records,
            };
        }

        /// <summary>
        /// Disposes the underlying <see cref="HttpClient"/> if it was created by this instance.
        /// </summary>
        public void Dispose()
        {
            if (_ownsHttpClient)
            {
                _httpClient.Dispose();
            }
        }

        private async Task<T> GetJsonAsync<T>(string path, CancellationToken cancellationToken)
        {
            string url = BuildUrl(path);
            string body = await GetTextAsync(path, "application/json", cancellationToken).ConfigureAwait(false);
            try
            {
                T? deserialized = JsonSerializer.Deserialize<T>(body, JsonOptions);
                if (deserialized == null)
                {
                    throw new TradingLookupException($"Empty JSON payload returned from {url}.", null, url);
                }

                return deserialized;
            }
            catch (JsonException ex)
            {
                throw new TradingLookupException($"Invalid JSON response from {url}: {ex.Message}", null, url, ex);
            }
        }

        private async Task<string> GetTextAsync(string path, string acceptHeader, CancellationToken cancellationToken)
        {
            string url = BuildUrl(path);
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.TryAddWithoutValidation("Accept", acceptHeader);
            request.Headers.TryAddWithoutValidation("User-Agent", _userAgent);

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException)
            {
                throw new TradingLookupException($"Network error requesting {url}: {ex.Message}", null, url, ex);
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new TradingLookupException(
                        $"HTTP {(int)response.StatusCode} requesting {url}.",
                        response.StatusCode,
                        url);
                }

#if NET8_0_OR_GREATER
                return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
#else
                return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
#endif
            }
        }

        private string BuildUrl(string path)
        {
            string trimmed = (path ?? string.Empty).Trim();
            if (trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            return $"{_baseUrl}/{trimmed.TrimStart('/')}";
        }

        private static string EnsureCfdWarning(string? rawWarning)
        {
            string text = (rawWarning ?? string.Empty).Trim();
            if (text.Length == 0
                || text.IndexOf(CfdWarningPrefix, StringComparison.Ordinal) < 0
                || string.Equals(text, CfdWarningPrefix, StringComparison.Ordinal))
            {
                return CfdRiskWarning;
            }

            return text;
        }

        private static string ReadColumn(Dictionary<string, string> row, string key)
        {
            return row.TryGetValue(key, out string? value) && value != null ? value : string.Empty;
        }

        private static bool ContainsNormalized(string? candidate, string normalizedNeedle)
        {
            if (candidate == null || candidate.Length == 0)
            {
                return false;
            }

            return Normalize(candidate).IndexOf(normalizedNeedle, StringComparison.Ordinal) >= 0;
        }

        private static string Normalize(string? value)
        {
            if (value == null || value.Length == 0)
            {
                return string.Empty;
            }

            var sb = new StringBuilder(value.Length);
            bool previousSpace = true;
            for (int i = 0; i < value.Length; i++)
            {
                char ch = char.ToLowerInvariant(value[i]);
                if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9'))
                {
                    sb.Append(ch);
                    previousSpace = false;
                }
                else if (!previousSpace)
                {
                    sb.Append(' ');
                    previousSpace = true;
                }
            }

            return sb.ToString().Trim();
        }
    }
}
