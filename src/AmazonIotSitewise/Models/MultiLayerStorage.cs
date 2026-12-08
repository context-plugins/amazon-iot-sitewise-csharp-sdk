using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record MultiLayerStorage
{
    [JsonPropertyName("customerManagedS3Storage")]
    public required CustomerManagedS3Storage CustomerManagedS3Storage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
