using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputationModelDataBindingValue
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelProperty")]
    public AssetModelPropertyBindingValue? AssetModelProperty { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetProperty")]
    public AssetPropertyBindingValue? AssetProperty { get; init; }

    /// <summary>
    /// Specifies a list of data binding value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("list")]
    public IReadOnlyList<ComputationModelDataBindingValue>? List { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComputationModelDataBindingValue? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelProperty.ValueEquals(other.AssetModelProperty)
            && AssetProperty.ValueEquals(other.AssetProperty)
            && List.ValueEquals(other.List)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelProperty);
        hash.AddValue(AssetProperty);
        hash.AddValue(List);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
