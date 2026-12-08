using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ResolveTo
{
    /// <summary>
    /// The ID of the asset that the resource resolves to.
    /// </summary>
    [JsonPropertyName("assetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
