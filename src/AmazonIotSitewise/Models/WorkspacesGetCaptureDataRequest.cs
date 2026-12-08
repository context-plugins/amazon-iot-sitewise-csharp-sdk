using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record WorkspacesGetCaptureDataRequest
{
    [JsonPropertyName("startTime")]
    public required TimeInNanos StartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("endTime")]
    public required TimeInNanos EndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time series ID that identifies the capture source. Mutually exclusive with propertyAlias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeSeriesId")]
    public string? TimeSeriesId { get; init; }

    /// <summary>
    /// The property alias that identifies the capture source. Mutually exclusive with timeSeriesId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyAlias")]
    public string? PropertyAlias { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("formatSettings")]
    public FormatSettings? FormatSettings { get; init; }

    /// <summary>
    /// The token from a previous response used to continue retrieving data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
