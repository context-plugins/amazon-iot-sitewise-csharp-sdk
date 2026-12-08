using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DataSegmentSummary
{
    /// <summary>
    /// The ID of the source dataset that contains the data segment.
    /// </summary>
    [JsonPropertyName("sourceDatasetId")]
    public required string SourceDatasetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the time series.
    /// </summary>
    [JsonPropertyName("timeSeriesId")]
    public required string TimeSeriesId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("startTimestamp")]
    public required TimeInNanos StartTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("endTimestamp")]
    public required TimeInNanos EndTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The alias of the time series.
    /// </summary>
    [JsonPropertyName("alias")]
    public required string Alias
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the time series.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required DataTypeAwsIoTSiteWiseDataSegmentsApi DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enrichment")]
    public DataSegmentEnrichment? Enrichment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
