using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record CreateAssetModelCompositeModelResponse
{
    /// <summary>
    /// The ID of the composed asset model. You can use this ID when you call other IoT SiteWise APIs.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelId")]
    public required string AssetModelCompositeModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The path to the composite model listing the parent composite models.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelPath")]
    public required IReadOnlyList<AssetModelCompositeModelPathSegment> AssetModelCompositeModelPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("assetModelStatus")]
    public required AssetModelStatusAwsIoTSiteWiseAssetModelsApi AssetModelStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelId")]
    public string? AssetModelId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateAssetModelCompositeModelResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetModelCompositeModelId.ValueEquals(other.AssetModelCompositeModelId)
            && AssetModelCompositeModelPath.ValueEquals(other.AssetModelCompositeModelPath)
            && AssetModelStatus.ValueEquals(other.AssetModelStatus)
            && AssetModelId.ValueEquals(other.AssetModelId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetModelCompositeModelId);
        hash.AddValue(AssetModelCompositeModelPath);
        hash.AddValue(AssetModelStatus);
        hash.AddValue(AssetModelId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
