using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DeleteAssetModelResponse
{
    /// <summary>
    /// The ID of the asset model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetModelId")]
    public string? AssetModelId { get; init; }

    [JsonPropertyName("assetModelStatus")]
    public required AssetModelStatusAwsIoTSiteWiseAssetModelsApi AssetModelStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
