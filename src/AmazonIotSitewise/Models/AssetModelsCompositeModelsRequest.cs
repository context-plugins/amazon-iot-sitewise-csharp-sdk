using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record AssetModelsCompositeModelsRequest
{
    /// <summary>
    /// An external ID to assign to the composite model. If the composite model is a derived composite model, or one nested inside a component model, you can only set the external ID using UpdateAssetModelCompositeModel and specifying the derived ID of the model or property from the created model it's a part of.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelExternalId")]
    public string? AssetModelCompositeModelExternalId { get; init; }

    /// <summary>
    /// The ID of the parent composite model in this asset model relationship.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentAssetModelCompositeModelId")]
    public string? ParentAssetModelCompositeModelId { get; init; }

    /// <summary>
    /// The ID of the composite model. IoT SiteWise automatically generates a unique ID for you, so this parameter is never required. However, if you prefer to supply your own ID instead, you can specify it here in UUID format. If you specify your own ID, it must be globally unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelId")]
    public string? AssetModelCompositeModelId { get; init; }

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
    /// The composite model type. Valid values are AWS/ALARM, CUSTOM, or AWS/L4E_ANOMALY.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelType")]
    public required string AssetModelCompositeModelType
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
    /// The ID of a component model which is reused to create this composite model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("composedAssetModelId")]
    public string? ComposedAssetModelId { get; init; }

    /// <summary>
    /// The property definitions of the composite model. For more information, see Inline custom composite models in the IoT SiteWise User Guide. You can specify up to 200 properties per composite model. For more information, see Quotas in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelProperties")]
    public IReadOnlyList<AssetModelPropertyDefinition>? AssetModelCompositeModelProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssetModelsCompositeModelsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelCompositeModelExternalId.ValueEquals(other.AssetModelCompositeModelExternalId)
            && ParentAssetModelCompositeModelId.ValueEquals(other.ParentAssetModelCompositeModelId)
            && AssetModelCompositeModelId.ValueEquals(other.AssetModelCompositeModelId)
            && AssetModelCompositeModelDescription.ValueEquals(other.AssetModelCompositeModelDescription)
            && AssetModelCompositeModelName.ValueEquals(other.AssetModelCompositeModelName)
            && AssetModelCompositeModelType.ValueEquals(other.AssetModelCompositeModelType)
            && ClientToken.ValueEquals(other.ClientToken)
            && ComposedAssetModelId.ValueEquals(other.ComposedAssetModelId)
            && AssetModelCompositeModelProperties.ValueEquals(other.AssetModelCompositeModelProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelCompositeModelExternalId);
        hash.AddValue(ParentAssetModelCompositeModelId);
        hash.AddValue(AssetModelCompositeModelId);
        hash.AddValue(AssetModelCompositeModelDescription);
        hash.AddValue(AssetModelCompositeModelName);
        hash.AddValue(AssetModelCompositeModelType);
        hash.AddValue(ClientToken);
        hash.AddValue(ComposedAssetModelId);
        hash.AddValue(AssetModelCompositeModelProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
