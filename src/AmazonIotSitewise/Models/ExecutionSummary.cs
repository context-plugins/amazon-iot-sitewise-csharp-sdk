using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ExecutionSummary
{
    /// <summary>
    /// The ID of the execution.
    /// </summary>
    [JsonPropertyName("executionId")]
    public required string ExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of action exectued.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionType")]
    public string? ActionType { get; init; }

    [JsonPropertyName("targetResource")]
    public required TargetResource TargetResource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version of the target resource.
    /// </summary>
    [JsonPropertyName("targetResourceVersion")]
    public required string TargetResourceVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolveTo")]
    public ResolveTo? ResolveTo { get; init; }

    /// <summary>
    /// The time the process started.
    /// </summary>
    [JsonPropertyName("executionStartTime")]
    public required DateTimeOffset ExecutionStartTime { get; init; }

    /// <summary>
    /// The time the process ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionEndTime")]
    public DateTimeOffset? ExecutionEndTime { get; init; }

    [JsonPropertyName("executionStatus")]
    public required ExecutionStatus ExecutionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The execution entity version associated with the summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionEntityVersion")]
    public string? ExecutionEntityVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
