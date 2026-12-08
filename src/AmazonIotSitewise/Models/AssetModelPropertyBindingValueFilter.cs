using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetModelPropertyBindingValueFilter
{
    /// <summary>
    /// The ID of the asset model containing the filter property. This identifies the specific asset model that contains the property of interest.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the property within the asset model to filter by. Only data bindings referencing this specific property of the specified asset model are matched.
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
