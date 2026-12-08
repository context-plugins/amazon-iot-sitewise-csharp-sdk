using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeAssetResponse
{
    /// <summary>
    /// The ID of the asset, in UUID format.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The external ID of the asset, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetExternalId")]
    public string? AssetExternalId { get; init; }

    /// <summary>
    /// The ARN of the asset, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:asset/${AssetId}
    /// </summary>
    [JsonPropertyName("assetArn")]
    public required string AssetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the asset.
    /// </summary>
    [JsonPropertyName("assetName")]
    public required string AssetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the asset model that was used to create the asset.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of asset properties for the asset. This object doesn't include properties that you define in composite models. You can find composite model properties in the assetCompositeModels object.
    /// </summary>
    [JsonPropertyName("assetProperties")]
    public required IReadOnlyList<AssetProperty> AssetProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of asset hierarchies that each contain a hierarchyId. A hierarchy specifies allowed parent/child asset relationships.
    /// </summary>
    [JsonPropertyName("assetHierarchies")]
    public required IReadOnlyList<AssetHierarchy> AssetHierarchies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The composite models for the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetCompositeModels")]
    public IReadOnlyList<AssetCompositeModel>? AssetCompositeModels { get; init; }

    /// <summary>
    /// The date the asset was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("assetCreationDate")]
    public required DateTimeOffset AssetCreationDate { get; init; }

    /// <summary>
    /// The date the asset was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("assetLastUpdateDate")]
    public required DateTimeOffset AssetLastUpdateDate { get; init; }

    [JsonPropertyName("assetStatus")]
    public required AssetStatus AssetStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetDescription")]
    public string? AssetDescription { get; init; }

    /// <summary>
    /// The list of the immediate child custom composite model summaries for the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetCompositeModelSummaries")]
    public IReadOnlyList<AssetCompositeModelSummary>? AssetCompositeModelSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetId.ValueEquals(other.AssetId)
            && AssetExternalId.ValueEquals(other.AssetExternalId)
            && AssetArn.ValueEquals(other.AssetArn)
            && AssetName.ValueEquals(other.AssetName)
            && AssetModelId.ValueEquals(other.AssetModelId)
            && AssetProperties.ValueEquals(other.AssetProperties)
            && AssetHierarchies.ValueEquals(other.AssetHierarchies)
            && AssetCompositeModels.ValueEquals(other.AssetCompositeModels)
            && AssetCreationDate.ValueEquals(other.AssetCreationDate)
            && AssetLastUpdateDate.ValueEquals(other.AssetLastUpdateDate)
            && AssetStatus.ValueEquals(other.AssetStatus)
            && AssetDescription.ValueEquals(other.AssetDescription)
            && AssetCompositeModelSummaries.ValueEquals(other.AssetCompositeModelSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetId);
        hash.AddValue(AssetExternalId);
        hash.AddValue(AssetArn);
        hash.AddValue(AssetName);
        hash.AddValue(AssetModelId);
        hash.AddValue(AssetProperties);
        hash.AddValue(AssetHierarchies);
        hash.AddValue(AssetCompositeModels);
        hash.AddValue(AssetCreationDate);
        hash.AddValue(AssetLastUpdateDate);
        hash.AddValue(AssetStatus);
        hash.AddValue(AssetDescription);
        hash.AddValue(AssetCompositeModelSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
