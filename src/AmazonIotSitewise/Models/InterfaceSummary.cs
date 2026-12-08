using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record InterfaceSummary
{
    /// <summary>
    /// The ID of the interface asset model that contains this property.
    /// </summary>
    [JsonPropertyName("interfaceAssetModelId")]
    public required string InterfaceAssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the property in the interface asset model that corresponds to this property.
    /// </summary>
    [JsonPropertyName("interfaceAssetModelPropertyId")]
    public required string InterfaceAssetModelPropertyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
