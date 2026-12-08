using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record StartQueryResponse
{
    /// <summary>
    /// The unique identifier for the query execution.
    /// </summary>
    [JsonPropertyName("queryId")]
    public required string QueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initial query status. The value is always SUBMITTED upon creation.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStartQueryResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
