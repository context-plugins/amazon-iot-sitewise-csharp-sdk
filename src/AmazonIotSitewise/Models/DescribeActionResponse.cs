using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribeActionResponse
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

    [JsonPropertyName("targetResource")]
    public required TargetResource TargetResource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the action definition.
    /// </summary>
    [JsonPropertyName("actionDefinitionId")]
    public required string ActionDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("actionPayload")]
    public required ActionPayload ActionPayload
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the action was executed.
    /// </summary>
    [JsonPropertyName("executionTime")]
    public required DateTimeOffset ExecutionTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveTo")]
    public ResolveTo? ResolveTo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
