using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record DescribeAssetModelResponse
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
    /// The external ID of the asset model, if any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelExternalId")]
    public string? AssetModelExternalId { get; init; }

    /// <summary>
    /// The ARN of the asset model, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:asset-model/${AssetModelId}
    /// </summary>
    [JsonPropertyName("assetModelArn")]
    public required string AssetModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the asset model.
    /// </summary>
    [JsonPropertyName("assetModelName")]
    public required string AssetModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of asset model. ASSET_MODEL – (default) An asset model that you can use to create assets. Can't be included as a component in another asset model. COMPONENT_MODEL – A reusable component that you can include in the composite models of other asset models. You can't create assets directly from this type of asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelType")]
    public AssetModelType? AssetModelType { get; init; }

    /// <summary>
    /// The asset model's description.
    /// </summary>
    [JsonPropertyName("assetModelDescription")]
    public required string AssetModelDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of asset properties for the asset model. This object doesn't include properties that you define in composite models. You can find composite model properties in the assetModelCompositeModels object.
    /// </summary>
    [JsonPropertyName("assetModelProperties")]
    public required IReadOnlyList<AssetModelProperty> AssetModelProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of asset model hierarchies that each contain a childAssetModelId and a hierarchyId (named id). A hierarchy specifies allowed parent/child asset relationships for an asset model.
    /// </summary>
    [JsonPropertyName("assetModelHierarchies")]
    public required IReadOnlyList<AssetModelHierarchy> AssetModelHierarchies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of built-in composite models for the asset model, such as those with those of type AWS/ALARMS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModels")]
    public IReadOnlyList<AssetModelCompositeModel>? AssetModelCompositeModels { get; init; }

    /// <summary>
    /// The list of the immediate child custom composite model summaries for the asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelCompositeModelSummaries")]
    public IReadOnlyList<AssetModelCompositeModelSummary>? AssetModelCompositeModelSummaries { get; init; }

    /// <summary>
    /// The date the asset model was created, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("assetModelCreationDate")]
    public required DateTimeOffset AssetModelCreationDate { get; init; }

    /// <summary>
    /// The date the asset model was last updated, in Unix epoch time.
    /// </summary>
    [JsonPropertyName("assetModelLastUpdateDate")]
    public required DateTimeOffset AssetModelLastUpdateDate { get; init; }

    [JsonPropertyName("assetModelStatus")]
    public required AssetModelStatusAwsIoTSiteWiseAssetModelsApi AssetModelStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the asset model. See Asset model versions in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelVersion")]
    public string? AssetModelVersion { get; init; }

    /// <summary>
    /// A list of interface details that describe the interfaces implemented by this asset model, including interface asset model IDs and property mappings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interfaceDetails")]
    public IReadOnlyList<InterfaceRelationship>? InterfaceDetails { get; init; }

    /// <summary>
    /// The entity tag (ETag) is a hash of the retrieved version of the asset model. It's used to make concurrent updates safely to the resource. See Optimistic locking for asset model writes in the IoT SiteWise User Guide. See Optimistic locking for asset model writes in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("eTag")]
    public string? ETag { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssetModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelId.ValueEquals(other.AssetModelId)
            && AssetModelExternalId.ValueEquals(other.AssetModelExternalId)
            && AssetModelArn.ValueEquals(other.AssetModelArn)
            && AssetModelName.ValueEquals(other.AssetModelName)
            && AssetModelType.ValueEquals(other.AssetModelType)
            && AssetModelDescription.ValueEquals(other.AssetModelDescription)
            && AssetModelProperties.ValueEquals(other.AssetModelProperties)
            && AssetModelHierarchies.ValueEquals(other.AssetModelHierarchies)
            && AssetModelCompositeModels.ValueEquals(other.AssetModelCompositeModels)
            && AssetModelCompositeModelSummaries.ValueEquals(other.AssetModelCompositeModelSummaries)
            && AssetModelCreationDate.ValueEquals(other.AssetModelCreationDate)
            && AssetModelLastUpdateDate.ValueEquals(other.AssetModelLastUpdateDate)
            && AssetModelStatus.ValueEquals(other.AssetModelStatus)
            && AssetModelVersion.ValueEquals(other.AssetModelVersion)
            && InterfaceDetails.ValueEquals(other.InterfaceDetails)
            && ETag.ValueEquals(other.ETag)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelId);
        hash.AddValue(AssetModelExternalId);
        hash.AddValue(AssetModelArn);
        hash.AddValue(AssetModelName);
        hash.AddValue(AssetModelType);
        hash.AddValue(AssetModelDescription);
        hash.AddValue(AssetModelProperties);
        hash.AddValue(AssetModelHierarchies);
        hash.AddValue(AssetModelCompositeModels);
        hash.AddValue(AssetModelCompositeModelSummaries);
        hash.AddValue(AssetModelCreationDate);
        hash.AddValue(AssetModelLastUpdateDate);
        hash.AddValue(AssetModelStatus);
        hash.AddValue(AssetModelVersion);
        hash.AddValue(InterfaceDetails);
        hash.AddValue(ETag);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
