using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ExecuteActionResponse
{
    /// <summary>
    /// The ID of the action.
    /// </summary>
    [JsonPropertyName("actionId")]
    public required string ActionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
