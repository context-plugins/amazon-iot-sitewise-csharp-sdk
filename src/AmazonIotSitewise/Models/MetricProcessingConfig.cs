using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record MetricProcessingConfig
{
    /// <summary>
    /// The compute location for the given metric property.
    /// </summary>
    [JsonPropertyName("computeLocation")]
    public required ComputeLocationMetricProcessingConfig ComputeLocation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
