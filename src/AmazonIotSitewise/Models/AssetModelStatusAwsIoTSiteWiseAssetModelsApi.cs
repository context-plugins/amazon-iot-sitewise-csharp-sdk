using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record AssetModelStatusAwsIoTSiteWiseAssetModelsApi
{
    /// <summary>
    /// The current state of the asset model.
    /// </summary>
    [JsonPropertyName("state")]
    public required StateAssetModelStatus State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorDetails? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
