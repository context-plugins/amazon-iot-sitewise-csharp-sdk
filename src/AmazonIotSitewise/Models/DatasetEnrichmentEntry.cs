using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DatasetEnrichmentEntry
{
    /// <summary>
    /// The enrichment status of the data type in the dataset.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAwsIoTSiteWiseDatasetsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date the data was last enriched, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastEnrichedAt")]
    public DateTimeOffset? LastEnrichedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
