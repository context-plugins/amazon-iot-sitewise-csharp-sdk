using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record EphemeralStorageConfiguration
{
    /// <summary>
    /// Storage type that determines I/O performance family and level.
    /// </summary>
    [JsonPropertyName("storageClass")]
    public required StorageClass StorageClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Storage volume size in GiB.
    /// </summary>
    [JsonPropertyName("storageSizeInGiB")]
    public required int StorageSizeInGiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
