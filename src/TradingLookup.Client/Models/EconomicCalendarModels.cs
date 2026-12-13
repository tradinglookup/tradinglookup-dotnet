using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Scheduled central bank and macroeconomic release calendar returned by
    /// <c>/data/agent/economic-releases.json</c>.
    /// Canonical page: https://tradinglookup.com/economic-calendar/
    /// </summary>
    public sealed class EconomicCalendarDataset
    {
        /// <summary>Gets or sets the dataset description.</summary>
        [JsonPropertyName("about")]
        public string? About { get; set; }

        /// <summary>Gets or sets the CC BY 4.0 license notice.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }

        /// <summary>Gets or sets the snapshot update date.</summary>
        [JsonPropertyName("updated")]
        public string? Updated { get; set; }

        /// <summary>Gets or sets the canonical calendar page URL.</summary>
        [JsonPropertyName("source_page")]
        public string SourcePage { get; set; } = "https://tradinglookup.com/economic-calendar/";

        /// <summary>Gets or sets the number of scheduled releases returned.</summary>
        [JsonPropertyName("count")]
        public int Count { get; set; }

        /// <summary>Gets or sets the scheduled economic releases.</summary>
        [JsonPropertyName("releases")]
        public List<EconomicRelease> Releases { get; set; } = new List<EconomicRelease>();
    }

    /// <summary>
    /// Individual scheduled macroeconomic or central bank release.
    /// </summary>
    public sealed class EconomicRelease
    {
        /// <summary>Gets or sets the deterministic event identifier.</summary>
        [JsonPropertyName("event_id")]
        public string EventId { get; set; } = string.Empty;

        /// <summary>Gets or sets the scheduled release date in YYYY-MM-DD format.</summary>
        [JsonPropertyName("date")]
        public string Date { get; set; } = string.Empty;

        /// <summary>Gets or sets the scheduled local release time (HH:mm).</summary>
        [JsonPropertyName("time_local")]
        public string? TimeLocal { get; set; }

        /// <summary>Gets or sets the IANA timezone identifier for <see cref="TimeLocal"/>.</summary>
        [JsonPropertyName("tz")]
        public string? Timezone { get; set; }

        /// <summary>Gets or sets the ISO 8601 UTC timestamp string.</summary>
        [JsonPropertyName("datetime_utc")]
        public string? DatetimeUtc { get; set; }

        /// <summary>Gets or sets the event series slug (such as <c>fomc</c> or <c>us-cpi</c>).</summary>
        [JsonPropertyName("event_slug")]
        public string EventSlug { get; set; } = string.Empty;

        /// <summary>Gets or sets the full event title.</summary>
        [JsonPropertyName("event_name")]
        public string EventName { get; set; } = string.Empty;

        /// <summary>Gets or sets the short event label.</summary>
        [JsonPropertyName("short")]
        public string? ShortName { get; set; }

        /// <summary>Gets or sets the issuing central bank or statistical agency.</summary>
        [JsonPropertyName("agency")]
        public string? Agency { get; set; }

        /// <summary>Gets or sets the two-letter ISO country code.</summary>
        [JsonPropertyName("country")]
        public string? Country { get; set; }

        /// <summary>Gets or sets the three-letter ISO currency code.</summary>
        [JsonPropertyName("currency")]
        public string? Currency { get; set; }

        /// <summary>Gets or sets the impact level (<c>high</c>, <c>medium</c>, or <c>low</c>).</summary>
        [JsonPropertyName("impact")]
        public string? Impact { get; set; }

        /// <summary>Gets or sets the reference period label.</summary>
        [JsonPropertyName("period")]
        public string? Period { get; set; }

        /// <summary>Gets or sets the official agency calendar URL.</summary>
        [JsonPropertyName("official_source_url")]
        public string? OfficialSourceUrl { get; set; }

        /// <summary>Gets or sets the canonical TradingLookup event page URL.</summary>
        [JsonPropertyName("page_url")]
        public string? PageUrl { get; set; }

        /// <summary>Gets or sets the verification date.</summary>
        [JsonPropertyName("checked")]
        public string? Checked { get; set; }
    }
}
