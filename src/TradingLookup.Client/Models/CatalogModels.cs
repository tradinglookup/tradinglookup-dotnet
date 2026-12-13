using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TradingLookup.Client.Models
{
    /// <summary>
    /// Master TradingLookup CC BY 4.0 dataset catalog returned by <c>/data/catalog.json</c>.
    /// Canonical reference page: https://tradinglookup.com/data/
    /// </summary>
    public sealed class DataCatalog
    {
        /// <summary>Gets or sets the catalog title.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the catalog summary description.</summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>Gets or sets the canonical catalog URL.</summary>
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>Gets or sets the data license URL.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }

        /// <summary>Gets or sets the catalog modification date.</summary>
        [JsonPropertyName("modified")]
        public string? Modified { get; set; }

        /// <summary>Gets or sets the number of datasets in the catalog.</summary>
        [JsonPropertyName("dataset_count")]
        public int DatasetCount { get; set; }

        /// <summary>Gets or sets the dataset entries listed in the catalog.</summary>
        [JsonPropertyName("datasets")]
        public List<CatalogDatasetEntry> Datasets { get; set; } = new List<CatalogDatasetEntry>();
    }

    /// <summary>
    /// Single dataset descriptor in <see cref="DataCatalog"/>.
    /// </summary>
    public sealed class CatalogDatasetEntry
    {
        /// <summary>Gets or sets the dataset identifier.</summary>
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        /// <summary>Gets or sets the human-readable dataset name.</summary>
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>Gets or sets the dataset description.</summary>
        [JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>Gets or sets the canonical TradingLookup reference page URL.</summary>
        [JsonPropertyName("page")]
        public string? Page { get; set; }

        /// <summary>Gets or sets the dataset license URL.</summary>
        [JsonPropertyName("licence")]
        public string? License { get; set; }

        /// <summary>Gets or sets the last modified date.</summary>
        [JsonPropertyName("modified")]
        public string? Modified { get; set; }

        /// <summary>Gets or sets the downloadable files belonging to this dataset.</summary>
        [JsonPropertyName("files")]
        public List<CatalogFileEntry> Files { get; set; } = new List<CatalogFileEntry>();
    }

    /// <summary>
    /// Downloadable CSV or JSON resource inside a <see cref="CatalogDatasetEntry"/>.
    /// </summary>
    public sealed class CatalogFileEntry
    {
        /// <summary>Gets or sets the direct download URL.</summary>
        [JsonPropertyName("url")]
        public string Url { get; set; } = string.Empty;

        /// <summary>Gets or sets the file format (such as <c>csv</c> or <c>json</c>).</summary>
        [JsonPropertyName("format")]
        public string? Format { get; set; }

        /// <summary>Gets or sets the optional file title.</summary>
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>Gets or sets the file size in bytes when published.</summary>
        [JsonPropertyName("bytes")]
        public long? Bytes { get; set; }

        /// <summary>Gets or sets the row count for tabular files when published.</summary>
        [JsonPropertyName("rows")]
        public int? Rows { get; set; }
    }
}
