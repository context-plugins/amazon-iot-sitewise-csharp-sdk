using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeAssetCompositeModelResponse
{
    /// <summary>
    /// The ID of the asset, in UUID format. This ID uniquely identifies the asset within IoT SiteWise and can be used with other IoT SiteWise APIs.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of a composite model on this asset.
    /// </summary>
    [JsonPropertyName("assetCompositeModelId")]
    public required string AssetCompositeModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An external ID to assign to the asset model. If the composite model is a component-based composite model, or one nested inside a component model, you can only set the external ID using UpdateAssetModelCompositeModel and specifying the derived ID of the model or property from the created model it's a part of.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetCompositeModelExternalId")]
    public string? AssetCompositeModelExternalId { get; init; }

    /// <summary>
    /// The path to the composite model listing the parent composite models.
    /// </summary>
    [JsonPropertyName("assetCompositeModelPath")]
    public required IReadOnlyList<AssetCompositeModelPathSegment> AssetCompositeModelPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique, friendly name for the composite model.
    /// </summary>
    [JsonPropertyName("assetCompositeModelName")]
    public required string AssetCompositeModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the composite model.
    /// </summary>
    [JsonPropertyName("assetCompositeModelDescription")]
    public required string AssetCompositeModelDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The composite model type. Valid values are AWS/ALARM, CUSTOM, or AWS/L4E_ANOMALY.
    /// </summary>
    [JsonPropertyName("assetCompositeModelType")]
    public required string AssetCompositeModelType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The property definitions of the composite model that was used to create the asset.
    /// </summary>
    [JsonPropertyName("assetCompositeModelProperties")]
    public required IReadOnlyList<AssetPropertyAwsIoTSiteWiseCompositeModelsApi> AssetCompositeModelProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of composite model summaries.
    /// </summary>
    [JsonPropertyName("assetCompositeModelSummaries")]
    public required IReadOnlyList<AssetCompositeModelSummary> AssetCompositeModelSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The available actions for a composite model on this asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionDefinitions")]
    public IReadOnlyList<ActionDefinition>? ActionDefinitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssetCompositeModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetId.ValueEquals(other.AssetId)
            && AssetCompositeModelId.ValueEquals(other.AssetCompositeModelId)
            && AssetCompositeModelExternalId.ValueEquals(other.AssetCompositeModelExternalId)
            && AssetCompositeModelPath.ValueEquals(other.AssetCompositeModelPath)
            && AssetCompositeModelName.ValueEquals(other.AssetCompositeModelName)
            && AssetCompositeModelDescription.ValueEquals(other.AssetCompositeModelDescription)
            && AssetCompositeModelType.ValueEquals(other.AssetCompositeModelType)
            && AssetCompositeModelProperties.ValueEquals(other.AssetCompositeModelProperties)
            && AssetCompositeModelSummaries.ValueEquals(other.AssetCompositeModelSummaries)
            && ActionDefinitions.ValueEquals(other.ActionDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetId);
        hash.AddValue(AssetCompositeModelId);
        hash.AddValue(AssetCompositeModelExternalId);
        hash.AddValue(AssetCompositeModelPath);
        hash.AddValue(AssetCompositeModelName);
        hash.AddValue(AssetCompositeModelDescription);
        hash.AddValue(AssetCompositeModelType);
        hash.AddValue(AssetCompositeModelProperties);
        hash.AddValue(AssetCompositeModelSummaries);
        hash.AddValue(ActionDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
