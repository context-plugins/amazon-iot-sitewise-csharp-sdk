using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetPropertyBindingValue
{
    /// <summary>
    /// The ID of the asset containing the property. This identifies the specific asset instance's property value used in the computation model.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the property within the asset. This identifies the specific property's value used in the computation model.
    /// </summary>
    [JsonPropertyName("propertyId")]
    public required string PropertyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
