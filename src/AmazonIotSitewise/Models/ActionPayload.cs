using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ActionPayload
{
    /// <summary>
    /// The payload of the action in a JSON string.
    /// </summary>
    [JsonPropertyName("stringValue")]
    public required string StringValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
