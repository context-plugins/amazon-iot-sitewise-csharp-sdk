using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record TimeInNanos
{
    /// <summary>
    /// The timestamp date, in seconds, in the Unix epoch format. Fractional nanosecond data is provided by offsetInNanos.
    /// </summary>
    [JsonPropertyName("timeInSeconds")]
    public required int TimeInSeconds { get; init; }

    /// <summary>
    /// The nanosecond offset from timeInSeconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offsetInNanos")]
    public int? OffsetInNanos { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
