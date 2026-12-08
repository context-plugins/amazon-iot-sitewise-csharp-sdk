using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record QueryStatistics
{
    /// <summary>
    /// The total number of rows returned by the query.
    /// </summary>
    [JsonPropertyName("rowCount")]
    public required int RowCount { get; init; }

    /// <summary>
    /// The total number of bytes scanned during query execution.
    /// </summary>
    [JsonPropertyName("bytesScanned")]
    public required int BytesScanned { get; init; }

    /// <summary>
    /// The total query execution time, in milliseconds.
    /// </summary>
    [JsonPropertyName("executionTimeInMillis")]
    public required int ExecutionTimeInMillis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
