using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DeleteAssetModelInterfaceRelationshipResponse
{
    /// <summary>
    /// The ID of the asset model.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the interface asset model.
    /// </summary>
    [JsonPropertyName("interfaceAssetModelId")]
    public required string InterfaceAssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the asset model, which has the following format. arn:${Partition}:iotsitewise:${Region}:${Account}:asset-model/${AssetModelId}
    /// </summary>
    [JsonPropertyName("assetModelArn")]
    public required string AssetModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("assetModelStatus")]
    public required AssetModelStatus AssetModelStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
