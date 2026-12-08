using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record PutAssetPropertyValueEntry
{
    /// <summary>
    /// The user specified ID for the entry. You can use this ID to identify which entries failed.
    /// </summary>
    [JsonPropertyName("entryId")]
    public required string EntryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the asset to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The ID of the asset property for this entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyId")]
    public string? PropertyId { get; init; }

    /// <summary>
    /// The alias that identifies the property, such as an OPC-UA server data stream path (for example, /company/windfarm/3/turbine/7/temperature). For more information, see Mapping industrial data streams to asset properties in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("propertyAlias")]
    public string? PropertyAlias { get; init; }

    /// <summary>
    /// The list of property values to upload. You can specify up to 10 propertyValues array elements.
    /// </summary>
    [JsonPropertyName("propertyValues")]
    public required IReadOnlyList<AssetPropertyValue> PropertyValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutAssetPropertyValueEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntryId.ValueEquals(other.EntryId)
            && AssetId.ValueEquals(other.AssetId)
            && PropertyId.ValueEquals(other.PropertyId)
            && PropertyAlias.ValueEquals(other.PropertyAlias)
            && PropertyValues.ValueEquals(other.PropertyValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntryId);
        hash.AddValue(AssetId);
        hash.AddValue(PropertyId);
        hash.AddValue(PropertyAlias);
        hash.AddValue(PropertyValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
