using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record KendraSourceDetail
{
    /// <summary>
    /// The knowledgeBaseArn details for the Kendra dataset source.
    /// </summary>
    [JsonPropertyName("knowledgeBaseArn")]
    public required string KnowledgeBaseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The roleARN details for the Kendra dataset source.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
