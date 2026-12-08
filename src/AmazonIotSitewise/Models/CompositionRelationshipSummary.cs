using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record CompositionRelationshipSummary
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
    /// The composite model type. Valid values are AWS/ALARM, CUSTOM, or AWS/L4E_ANOMALY.
    /// </summary>
    [JsonPropertyName("assetModelCompositeModelType")]
    public required string AssetModelCompositeModelType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
