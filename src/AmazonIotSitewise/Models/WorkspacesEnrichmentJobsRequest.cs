using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record WorkspacesEnrichmentJobsRequest
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("jobConfiguration")]
    public required EnrichmentJobConfiguration JobConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional unique token that makes the operation idempotent. If you submit the same request with the same token within the idempotency window, the service returns the original job without creating a duplicate. Use a UUID or timestamp-based token for each unique request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
