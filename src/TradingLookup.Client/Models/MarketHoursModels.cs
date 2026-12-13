using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Global stock exchange trading hours and holiday schedule returned by <c>/data/market-hours.json</c>.
    /// Canonical pages: https://tradinglookup.com/markets/ and https://tradinglookup.com/market-hours/
    /// </summary>
    public sealed class MarketHoursDataset
    {
        /// <summary>Gets or sets the snapshot date.</summary>
        [JsonPropertyName("as_of")]
        public string? AsOf { get; set; }

        /// <summary>Gets or sets the canonical market hours reference URL.</summary>
        [JsonIgnore]
        public string CanonicalUrl { get; set; } = "https://tradinglookup.com/market-hours/";

        /// <summary>Gets or sets the CC BY 4.0 data license URL.</summary>
        [JsonIgnore]
        public string License { get; set; } = TradingLookupClient.CcBy40LicenseUrl;

        /// <summary>Gets or sets the exchange trading schedules.</summary>
        [JsonPropertyName("exchanges")]
        public List<ExchangeSchedule> Exchanges { get; set; } = new List<ExchangeSchedule>();
    }

    /// <summary>
    /// Official trading session and holiday schedule for one stock exchange.
    /// </summary>
    public sealed class ExchangeSchedule
    {
        /// <summary>Gets or sets the exchange URL slug (such as <c>nyse</c> or <c>lse</c>).</summary>
        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Gets or sets the full exchange name.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the short exchange acronym (such as <c>NYSE</c>).</summary>
        [JsonPropertyName("short")]
        public string ShortName { get; set; } = string.Empty;

        /// <summary>Gets or sets the two-letter ISO country code.</summary>
        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        /// <summary>Gets or sets the IANA timezone identifier.</summary>
        [JsonPropertyName("tz")]
        public string Timezone { get; set; } = string.Empty;

        /// <summary>Gets or sets any supplemental hours note.</summary>
        [JsonPropertyName("hours_note")]
        public string? HoursNote { get; set; }

        /// <summary>Gets or sets trading weekdays when non-standard.</summary>
        [JsonPropertyName("weekdays")]
        public string? Weekdays { get; set; }

        /// <summary>Gets or sets the daily trading sessions.</summary>
        [JsonPropertyName("sessions")]
        public List<ExchangeSession> Sessions { get; set; } = new List<ExchangeSession>();

        /// <summary>Gets or sets scheduled full-day market holidays.</summary>
        [JsonPropertyName("holidays")]
        public List<ExchangeHoliday> Holidays { get; set; } = new List<ExchangeHoliday>();
    }

    /// <summary>
    /// One daily trading session window in exchange local time.
    /// </summary>
    public sealed class ExchangeSession
    {
        /// <summary>Gets or sets the session name.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the session open time in HH:mm local time.</summary>
        [JsonPropertyName("open")]
        public string Open { get; set; } = string.Empty;

        /// <summary>Gets or sets the session close time in HH:mm local time.</summary>
        [JsonPropertyName("close")]
        public string Close { get; set; } = string.Empty;

        /// <summary>Gets or sets optional weekday applicability.</summary>
        [JsonPropertyName("days")]
        public string? Days { get; set; }
    }

    /// <summary>
    /// Full-day exchange holiday entry.
    /// </summary>
    public sealed class ExchangeHoliday
    {
        /// <summary>Gets or sets the holiday date in YYYY-MM-DD format.</summary>
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        /// <summary>Gets or sets the holiday name.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
