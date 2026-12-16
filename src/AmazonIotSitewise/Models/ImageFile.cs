using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ImageFile
{
    /// <summary>
    /// The image file contents, represented as a base64-encoded string. The file size must be less than 1 MB.
    /// </summary>
    [JsonPropertyName("data")]
    public required string Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The file type of the image.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("type")]
    public string Type { get; private init; } = "PNG";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
