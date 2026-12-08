using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetModelsCompositeModelsRequestUpdateAssetModelCompositeModel
{
    /// <summary>
    /// An external ID to assign to the asset model. You can only set the external ID of the asset model if it wasn't set when it was created, or you're setting it to the exact same thing as when it was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelExternalId")]
    public string? AssetModelCompositeModelExternalId { get; init; }

    /// <summary>
    /// A description for the composite model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelDescription")]
    public string? AssetModelCompositeModelDescription { get; init; }

    /// <summary>
    /// A unique name for the composite model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelName")]
    public required string AssetModelCompositeModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique case-sensitive identifier that you can provide to ensure the idempotency of the request. Don't reuse this client token if a new idempotent request is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The property definitions of the composite model. For more information, see Inline custom composite models in the IoT SiteWise User Guide. You can specify up to 200 properties per composite model. For more information, see Quotas in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelProperties")]
    public IReadOnlyList<AssetModelProperty>? AssetModelCompositeModelProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetModelsCompositeModelsRequestUpdateAssetModelCompositeModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelCompositeModelExternalId.ValueEquals(other.AssetModelCompositeModelExternalId)
            && AssetModelCompositeModelDescription.ValueEquals(other.AssetModelCompositeModelDescription)
            && AssetModelCompositeModelName.ValueEquals(other.AssetModelCompositeModelName)
            && ClientToken.ValueEquals(other.ClientToken)
            && AssetModelCompositeModelProperties.ValueEquals(other.AssetModelCompositeModelProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelCompositeModelExternalId);
        hash.AddValue(AssetModelCompositeModelDescription);
        hash.AddValue(AssetModelCompositeModelName);
        hash.AddValue(ClientToken);
        hash.AddValue(AssetModelCompositeModelProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
