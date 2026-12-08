using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record FailedDataSegmentDeletion
{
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
    /// The error code for the failed deletion.
    /// </summary>
    [JsonPropertyName("errorCode")]
    public required ErrorCodeFailedDataSegmentDeletion ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error message for the failed deletion.
    /// </summary>
    [JsonPropertyName("errorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
