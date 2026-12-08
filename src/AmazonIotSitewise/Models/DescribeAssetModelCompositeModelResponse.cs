using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeAssetModelCompositeModelResponse
{
    /// <summary>
    /// The ID of the asset model, in UUID format.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of a composite model on this asset model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelId")]
    public required string AssetModelCompositeModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external ID of a composite model on this asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelExternalId")]
    public string? AssetModelCompositeModelExternalId { get; init; }

    /// <summary>
    /// The path to the composite model listing the parent composite models.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelPath")]
    public required IReadOnlyList<AssetModelCompositeModelPathSegment> AssetModelCompositeModelPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique, friendly name for the composite model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelName")]
    public required string AssetModelCompositeModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the composite model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelDescription")]
    public required string AssetModelCompositeModelDescription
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
    /// The property definitions of the composite model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelProperties")]
    public required IReadOnlyList<AssetModelProperty> AssetModelCompositeModelProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compositionDetails")]
    public CompositionDetails? CompositionDetails { get; init; }

    /// <summary>
    /// The list of composite model summaries for the composite model.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelSummaries")]
    public required IReadOnlyList<AssetModelCompositeModelSummary> AssetModelCompositeModelSummaries
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The available actions for a composite model on this asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionDefinitions")]
    public IReadOnlyList<ActionDefinition>? ActionDefinitions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssetModelCompositeModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelId.ValueEquals(other.AssetModelId)
            && AssetModelCompositeModelId.ValueEquals(other.AssetModelCompositeModelId)
            && AssetModelCompositeModelExternalId.ValueEquals(other.AssetModelCompositeModelExternalId)
            && AssetModelCompositeModelPath.ValueEquals(other.AssetModelCompositeModelPath)
            && AssetModelCompositeModelName.ValueEquals(other.AssetModelCompositeModelName)
            && AssetModelCompositeModelDescription.ValueEquals(other.AssetModelCompositeModelDescription)
            && AssetModelCompositeModelType.ValueEquals(other.AssetModelCompositeModelType)
            && AssetModelCompositeModelProperties.ValueEquals(other.AssetModelCompositeModelProperties)
            && CompositionDetails.ValueEquals(other.CompositionDetails)
            && AssetModelCompositeModelSummaries.ValueEquals(other.AssetModelCompositeModelSummaries)
            && ActionDefinitions.ValueEquals(other.ActionDefinitions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelId);
        hash.AddValue(AssetModelCompositeModelId);
        hash.AddValue(AssetModelCompositeModelExternalId);
        hash.AddValue(AssetModelCompositeModelPath);
        hash.AddValue(AssetModelCompositeModelName);
        hash.AddValue(AssetModelCompositeModelDescription);
        hash.AddValue(AssetModelCompositeModelType);
        hash.AddValue(AssetModelCompositeModelProperties);
        hash.AddValue(CompositionDetails);
        hash.AddValue(AssetModelCompositeModelSummaries);
        hash.AddValue(ActionDefinitions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
