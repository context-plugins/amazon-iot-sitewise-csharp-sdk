using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record FormatSettings
{
    /// <summary>
    /// The target frame rate for the output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("framesPerSecond")]
    public int? FramesPerSecond { get; init; }

    /// <summary>
    /// The target width of the output, in pixels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("widthInPixels")]
    public int? WidthInPixels { get; init; }

    /// <summary>
    /// The target height of the output, in pixels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("heightInPixels")]
    public int? HeightInPixels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
