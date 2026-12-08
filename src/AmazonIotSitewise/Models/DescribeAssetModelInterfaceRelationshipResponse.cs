using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeAssetModelInterfaceRelationshipResponse
{
    /// <summary>
    /// The ID of the asset model.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the interface asset model.
    /// </summary>
    [JsonPropertyName("interfaceAssetModelId")]
    public required string InterfaceAssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of property mappings between the interface asset model and the asset model where the interface is applied.
    /// </summary>
    [JsonPropertyName("propertyMappings")]
    public required IReadOnlyList<PropertyMapping> PropertyMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of hierarchy mappings between the interface asset model and the asset model where the interface is applied.
    /// </summary>
    [JsonPropertyName("hierarchyMappings")]
    public required IReadOnlyList<HierarchyMapping> HierarchyMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssetModelInterfaceRelationshipResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelId.ValueEquals(other.AssetModelId)
            && InterfaceAssetModelId.ValueEquals(other.InterfaceAssetModelId)
            && PropertyMappings.ValueEquals(other.PropertyMappings)
            && HierarchyMappings.ValueEquals(other.HierarchyMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelId);
        hash.AddValue(InterfaceAssetModelId);
        hash.AddValue(PropertyMappings);
        hash.AddValue(HierarchyMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
