using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record TransformProcessingConfig
{
    /// <summary>
    /// The compute location for the given transform property.
    /// </summary>
    [JsonPropertyName("computeLocation")]
    public required ComputeLocation ComputeLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forwardingConfig")]
    public ForwardingConfig? ForwardingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
