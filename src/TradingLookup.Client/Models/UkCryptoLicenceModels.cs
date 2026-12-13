using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Summary JSON returned by <c>/data/crypto-licence-uk-summary.json</c>.
    /// Canonical page: https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/
    /// </summary>
    public sealed class UkCryptoLicenceSummary
    {
        /// <summary>Gets or sets the tracker title.</summary>
        [JsonPropertyName("title")]
        public string Title { get; set; } = "UK Crypto Licence Tracker";

        /// <summary>Gets or sets the snapshot date.</summary>
        [JsonPropertyName("as_of")]
        public string? AsOf { get; set; }

        /// <summary>Gets or sets the short summary sentence.</summary>
        [JsonPropertyName("headline_short")]
        public string? HeadlineShort { get; set; }

        /// <summary>Gets or sets the total number of tracked UK-used crypto platforms.</summary>
        [JsonPropertyName("count")]
        public int Count { get; set; }

        /// <summary>Gets or sets the count of platforms on the FCA cryptoasset register.</summary>
        [JsonPropertyName("fca_registered")]
        public int FcaRegistered { get; set; }

        /// <summary>Gets or sets the count of platforms not on the FCA cryptoasset register.</summary>
        [JsonPropertyName("not_on_fca_register")]
        public int NotOnFcaRegister { get; set; }

        /// <summary>Gets or sets the count of platforms with an FCA Warning List entry.</summary>
        [JsonPropertyName("fca_warning_list")]
        public int FcaWarningList { get; set; }

        /// <summary>Gets or sets the CC BY 4.0 license string.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }
    }

    /// <summary>
    /// One crypto platform record parsed from <c>/data/crypto-licence-uk.csv</c>.
    /// </summary>
    public sealed class UkCryptoLicenceRecord
    {
        /// <summary>Gets or sets the platform slug.</summary>
        public string FirmSlug { get; set; } = string.Empty;

        /// <summary>Gets or sets the platform display name.</summary>
        public string FirmName { get; set; } = string.Empty;

        /// <summary>Gets or sets the platform category (such as <c>exchange</c>).</summary>
        public string PlatformType { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable FCA register status label.</summary>
        public string TrackerLabel { get; set; } = string.Empty;

        /// <summary>Gets or sets the normalized status code (such as <c>registered</c> or <c>warning</c>).</summary>
        public string TrackerLabelCode { get; set; } = string.Empty;

        /// <summary>Gets or sets the FCA MLR registration status.</summary>
        public string FcaMlrStatus { get; set; } = string.Empty;

        /// <summary>Gets or sets the registered FCA legal entity name.</summary>
        public string FcaMlrEntity { get; set; } = string.Empty;

        /// <summary>Gets or sets the FCA Firm Reference Number (FRN).</summary>
        public string FcaFrn { get; set; } = string.Empty;

        /// <summary>Gets or sets the official FCA register record URL.</summary>
        public string FcaRegisterUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets the FCA Warning List status.</summary>
        public string FcaWarning { get; set; } = string.Empty;

        /// <summary>Gets or sets the FCA Warning List URL when present.</summary>
        public string FcaWarningUrl { get; set; } = string.Empty;

        /// <summary>Gets or sets the named financial promotions approver when present.</summary>
        public string Approver { get; set; } = string.Empty;

        /// <summary>Gets or sets the verification date.</summary>
        public string CheckedAt { get; set; } = string.Empty;
    }

    /// <summary>
    /// Combined UK FCA cryptoasset register summary and per-platform records.
    /// Canonical page: https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/
    /// </summary>
    public sealed class UkCryptoLicenceDataset
    {
        /// <summary>Gets or sets the tracker summary metadata.</summary>
        public UkCryptoLicenceSummary Summary { get; set; } = new UkCryptoLicenceSummary();

        /// <summary>Gets or sets the canonical reference URL.</summary>
        public string CanonicalUrl { get; set; } = "https://tradinglookup.com/crypto-exchanges/uk-licence-tracker/";

        /// <summary>Gets or sets the CC BY 4.0 license string or URL.</summary>
        public string License { get; set; } = TradingLookupClient.CcBy40LicenseUrl;

        /// <summary>Gets or sets the filtered per-platform FCA register records.</summary>
        public List<UkCryptoLicenceRecord> Records { get; set; } = new List<UkCryptoLicenceRecord>();
    }
}
