using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record HierarchyMapping
{
    /// <summary>
    /// The ID of the hierarchy in the asset model where the interface is applied.
    /// </summary>
    [JsonPropertyName("assetModelHierarchyId")]
    public required string AssetModelHierarchyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the hierarchy in the interface asset model.
    /// </summary>
    [JsonPropertyName("interfaceAssetModelHierarchyId")]
    public required string InterfaceAssetModelHierarchyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
