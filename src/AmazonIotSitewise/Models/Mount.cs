using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record Mount
{
    /// <summary>
    /// A unique name for the mount within the task.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The relative path under the service-owned mount root where this mount is attached inside the container.
    /// </summary>
    [JsonPropertyName("relativePath")]
    public required string RelativePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("source")]
    public required MountSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of storage used for the mount.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("storageType")]
    public string StorageType { get; private init; } = "SHARED_STORAGE";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
