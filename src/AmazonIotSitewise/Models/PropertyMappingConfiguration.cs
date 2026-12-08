using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record PropertyMappingConfiguration
{
    /// <summary>
    /// If true, properties are matched by name between the interface asset model and the asset model where the interface is applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchByPropertyName")]
    public bool? MatchByPropertyName { get; init; }

    /// <summary>
    /// If true, missing properties from the interface asset model are automatically created in the asset model where the interface is applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createMissingProperty")]
    public bool? CreateMissingProperty { get; init; }

    /// <summary>
    /// A list of specific property mappings that override the automatic mapping by name when an interface is applied to an asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public IReadOnlyList<PropertyMapping>? Overrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PropertyMappingConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MatchByPropertyName.ValueEquals(other.MatchByPropertyName)
            && CreateMissingProperty.ValueEquals(other.CreateMissingProperty)
            && Overrides.ValueEquals(other.Overrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MatchByPropertyName);
        hash.AddValue(CreateMissingProperty);
        hash.AddValue(Overrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
