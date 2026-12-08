using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetPropertyBindingValueFilter
{
    /// <summary>
    /// The ID of the asset containing the property to filter by. This identifies the specific asset instance containing the property of interest.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the property within the asset to filter by. Only data bindings referencing this specific property of the specified asset are matched.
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
