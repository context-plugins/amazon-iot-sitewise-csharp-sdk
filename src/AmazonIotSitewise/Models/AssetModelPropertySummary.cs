using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record AssetModelPropertySummary
{
    /// <summary>
    /// The ID of the property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The external ID of the property. For more information, see Using external IDs in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The name of the property.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the property.
    /// </summary>
    [JsonPropertyName("dataType")]
    public required DataTypeAssetModelPropertySummary DataType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the structure for this property. This parameter exists on properties that have the STRUCT data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataTypeSpec")]
    public string? DataTypeSpec { get; init; }

    /// <summary>
    /// The unit (such as Newtons or RPM) of the property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    [JsonPropertyName("type")]
    public required PropertyType Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the composite model that contains the asset model property.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelId")]
    public string? AssetModelCompositeModelId { get; init; }

    /// <summary>
    /// The structured path to the property from the root of the asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public IReadOnlyList<AssetModelPropertyPathSegment>? Path { get; init; }

    /// <summary>
    /// A list of interface summaries that describe which interfaces this property belongs to, including the interface asset model ID and the corresponding property ID in the interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interfaceSummaries")]
    public IReadOnlyList<InterfaceSummary>? InterfaceSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetModelPropertySummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && ExternalId.ValueEquals(other.ExternalId)
            && Name.ValueEquals(other.Name)
            && DataType.ValueEquals(other.DataType)
            && DataTypeSpec.ValueEquals(other.DataTypeSpec)
            && Unit.ValueEquals(other.Unit)
            && Type.ValueEquals(other.Type)
            && AssetModelCompositeModelId.ValueEquals(other.AssetModelCompositeModelId)
            && Path.ValueEquals(other.Path)
            && InterfaceSummaries.ValueEquals(other.InterfaceSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(ExternalId);
        hash.AddValue(Name);
        hash.AddValue(DataType);
        hash.AddValue(DataTypeSpec);
        hash.AddValue(Unit);
        hash.AddValue(Type);
        hash.AddValue(AssetModelCompositeModelId);
        hash.AddValue(Path);
        hash.AddValue(InterfaceSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
