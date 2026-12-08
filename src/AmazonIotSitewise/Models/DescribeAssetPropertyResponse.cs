using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeAssetPropertyResponse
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
    /// The external ID of the asset. For more information, see Using external IDs in the IoT SiteWise User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetExternalId")]
    public string? AssetExternalId { get; init; }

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
    /// The ID of the asset model, in UUID format.
    /// </summary>
    [JsonPropertyName("assetModelId")]
    public required string AssetModelId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assetProperty")]
    public Property? AssetProperty { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compositeModel")]
    public CompositeModelProperty? CompositeModel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
