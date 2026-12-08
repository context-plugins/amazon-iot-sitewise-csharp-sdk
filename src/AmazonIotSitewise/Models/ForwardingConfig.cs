using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record ForwardingConfig
{
    /// <summary>
    /// The forwarding state for the given property.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAwsIoTSiteWiseAssetModelsApi State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
