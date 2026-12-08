using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;
using AmazonIotSitewise.Models.Enums;

namespace AmazonIotSitewise.Models;

public record StartSearchResponse
{
    /// <summary>
    /// The unique identifier assigned to the newly started search.
    /// </summary>
    [JsonPropertyName("searchId")]
    public required string SearchId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workspace the search runs against.
    /// </summary>
    [JsonPropertyName("workspaceName")]
    public required string WorkspaceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The initial status of the search. A newly started search is QUEUED.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusStartSearchResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The group identifier associated with the search, if one was supplied on the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("groupId")]
    public string? GroupId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
