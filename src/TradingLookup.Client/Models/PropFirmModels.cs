using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Prop firm rules and plans snapshot returned by <c>/data/agent/prop-plans/{market}.json</c>.
    /// Canonical pages: https://tradinglookup.com/prop-firms/ and https://tradinglookup.com/prop-firms/tools/
    /// </summary>
    public sealed class PropFirmsDataset
    {
        /// <summary>Gets or sets the dataset summary note.</summary>
        [JsonPropertyName("about")]
        public string? About { get; set; }

        /// <summary>Gets or sets the CC BY 4.0 license notice.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }

        /// <summary>Gets or sets the market segment (<c>futures</c>, <c>forex</c>, or <c>crypto</c>).</summary>
        [JsonPropertyName("market")]
        public string Market { get; set; } = string.Empty;

        /// <summary>Gets or sets the snapshot verification date.</summary>
        [JsonPropertyName("updated")]
        public string? Updated { get; set; }

        /// <summary>Gets or sets the canonical reference URL for this market segment.</summary>
        [JsonIgnore]
        public string CanonicalUrl { get; set; } = "https://tradinglookup.com/prop-firms/";

        /// <summary>Gets or sets firm metadata keyed by firm slug.</summary>
        [JsonPropertyName("firms")]
        public Dictionary<string, PropFirmRecord> Firms { get; set; } = new Dictionary<string, PropFirmRecord>();

        /// <summary>Gets or sets individual priced evaluation and funded plans.</summary>
        [JsonPropertyName("plans")]
        public List<PropPlanRecord> Plans { get; set; } = new List<PropPlanRecord>();
    }

    /// <summary>
    /// Prop firm rule metadata from TradingLookup primary ledgers.
    /// </summary>
    public sealed class PropFirmRecord
    {
        /// <summary>Gets or sets the URL slug.</summary>
        [JsonPropertyName("slug")]
        public string Slug { get; set; } = string.Empty;

        /// <summary>Gets or sets the display name.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the market segment.</summary>
        [JsonPropertyName("market")]
        public string? Market { get; set; }

        /// <summary>Gets or sets the official firm website URL.</summary>
        [JsonPropertyName("website")]
        public string? Website { get; set; }

        /// <summary>Gets or sets the TradingLookup facts page URL.</summary>
        [JsonPropertyName("facts_page")]
        public string? FactsPage { get; set; }

        /// <summary>Gets or sets the last verification date.</summary>
        [JsonPropertyName("checked")]
        public string? Checked { get; set; }

        /// <summary>Gets or sets the published profit split summary.</summary>
        [JsonPropertyName("profit_split")]
        public string? ProfitSplit { get; set; }

        /// <summary>Gets or sets the published drawdown rule summary.</summary>
        [JsonPropertyName("drawdown")]
        public string? Drawdown { get; set; }

        /// <summary>Gets or sets the published consistency rule summary.</summary>
        [JsonPropertyName("consistency_rule")]
        public string? ConsistencyRule { get; set; }

        /// <summary>Gets or sets the evaluation time limit note.</summary>
        [JsonPropertyName("time_limit")]
        public string? TimeLimit { get; set; }

        /// <summary>Gets or sets whether US residents are accepted according to firm pages.</summary>
        [JsonPropertyName("us_residents")]
        public string? UsResidents { get; set; }

        /// <summary>Gets or sets whether on-chain payout proof records exist for this firm.</summary>
        [JsonPropertyName("has_onchain_payout_proof")]
        public bool HasOnchainPayoutProof { get; set; }

        /// <summary>Gets or sets supported trading platforms (such as NinjaTrader, Tradovate, or cTrader).</summary>
        [JsonPropertyName("platforms")]
        public List<string>? Platforms { get; set; }
    }

    /// <summary>
    /// Individual prop firm account plan with fee and drawdown details.
    /// </summary>
    public sealed class PropPlanRecord
    {
        /// <summary>Gets or sets the parent firm slug.</summary>
        [JsonPropertyName("firm")]
        public string Firm { get; set; } = string.Empty;

        /// <summary>Gets or sets the plan title.</summary>
        [JsonPropertyName("plan")]
        public string Plan { get; set; } = string.Empty;

        /// <summary>Gets or sets the nominal account size in USD.</summary>
        [JsonPropertyName("account_size_usd")]
        public int? AccountSizeUsd { get; set; }

        /// <summary>Gets or sets the published evaluation fee in USD (excluding promo codes).</summary>
        [JsonPropertyName("price_usd")]
        public decimal? PriceUsd { get; set; }

        /// <summary>Gets or sets the published activation fee in USD.</summary>
        [JsonPropertyName("activation_fee_usd")]
        public decimal? ActivationFeeUsd { get; set; }

        /// <summary>Gets or sets the combined evaluation plus activation cost in USD.</summary>
        [JsonPropertyName("cost_to_funded_usd")]
        public decimal? CostToFundedUsd { get; set; }

        /// <summary>Gets or sets the billing cadence (<c>monthly</c> or <c>one-off</c>).</summary>
        [JsonPropertyName("billing")]
        public string? Billing { get; set; }

        /// <summary>Gets or sets the plan drawdown specification.</summary>
        [JsonPropertyName("drawdown")]
        public string? Drawdown { get; set; }

        /// <summary>Gets or sets the profit split specification.</summary>
        [JsonPropertyName("profit_split")]
        public string? ProfitSplit { get; set; }

        /// <summary>Gets or sets the evaluation step format (such as <c>1-step</c>, <c>2-step</c>, or <c>instant</c>).</summary>
        [JsonPropertyName("steps")]
        public string? Steps { get; set; }
    }
}
