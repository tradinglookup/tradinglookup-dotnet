using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Retail CFD account loss rates dataset returned by <c>/data/agent/cfd-loss-rates.json</c>.
    /// Canonical page: https://tradinglookup.com/brokers/cfd-loss-rates/
    /// </summary>
    public sealed class CfdLossRatesDataset
    {
        /// <summary>Gets or sets the dataset description.</summary>
        [JsonPropertyName("about")]
        public string? About { get; set; }

        /// <summary>Gets or sets the mandatory verbatim FCA COBS 22.5 CFD risk warning.</summary>
        [JsonPropertyName("risk_warning")]
        public string RiskWarning { get; set; } = TradingLookupClient.CfdRiskWarning;

        /// <summary>Gets or sets the CC BY 4.0 license notice.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }

        /// <summary>Gets or sets the dataset update date.</summary>
        [JsonPropertyName("updated")]
        public string? Updated { get; set; }

        /// <summary>Gets or sets the canonical source page URL.</summary>
        [JsonPropertyName("source_page")]
        public string SourcePage { get; set; } = "https://tradinglookup.com/brokers/cfd-loss-rates/";

        /// <summary>Gets or sets the number of broker records returned.</summary>
        [JsonPropertyName("count")]
        public int Count { get; set; }

        /// <summary>Gets or sets the per-broker retail CFD loss-rate records.</summary>
        [JsonPropertyName("brokers")]
        public List<CfdBrokerLossRate> Brokers { get; set; } = new List<CfdBrokerLossRate>();
    }

    /// <summary>
    /// Single CFD provider's regulator-mandated retail account loss-rate disclosure.
    /// </summary>
    public sealed class CfdBrokerLossRate
    {
        /// <summary>Gets or sets the broker brand name.</summary>
        [JsonPropertyName("broker")]
        public string Broker { get; set; } = string.Empty;

        /// <summary>Gets or sets the broker slug.</summary>
        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Gets or sets the percentage of retail CFD accounts losing money.</summary>
        [JsonPropertyName("loss_pct")]
        public decimal? LossPct { get; set; }

        /// <summary>Gets or sets the legal entity name when stated.</summary>
        [JsonPropertyName("legal_entity")]
        public string? LegalEntity { get; set; }

        /// <summary>Gets or sets whether the legal entity was confirmed against official registers.</summary>
        [JsonPropertyName("entity_confirmed")]
        public bool EntityConfirmed { get; set; }

        /// <summary>Gets or sets the regulator identifier (such as <c>FCA</c> or <c>CySEC</c>).</summary>
        [JsonPropertyName("regulator")]
        public string? Regulator { get; set; }

        /// <summary>Gets or sets the verbatim risk warning text read from the broker website.</summary>
        [JsonPropertyName("warning_text")]
        public string? WarningText { get; set; }

        /// <summary>Gets or sets the verification date.</summary>
        [JsonPropertyName("checked")]
        public string? Checked { get; set; }

        /// <summary>Gets or sets the broker source URL read during verification.</summary>
        [JsonPropertyName("source_url")]
        public string? SourceUrl { get; set; }

        /// <summary>Gets or sets the canonical TradingLookup broker page URL.</summary>
        [JsonPropertyName("page_url")]
        public string? PageUrl { get; set; }
    }
}
