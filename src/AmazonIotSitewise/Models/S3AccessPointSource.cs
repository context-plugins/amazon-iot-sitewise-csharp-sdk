using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record S3AccessPointSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the S3 access point.
    /// </summary>
    [JsonPropertyName("accessPointArn")]
    public required string AccessPointArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional key prefix to scope the mount to a subset of objects at the access point.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
