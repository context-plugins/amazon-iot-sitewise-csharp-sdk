using System;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record PipelineExecutionSummary
{
    /// <summary>
    /// The unique identifier of the pipeline execution.
    /// </summary>
    [JsonPropertyName("pipelineExecutionId")]
    public required string PipelineExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pipeline version this execution ran against.
    /// </summary>
    [JsonPropertyName("pipelineVersion")]
    public required string PipelineVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required PipelineExecutionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Scheduling priority for the execution. When not specified, defaults to lowest priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionPriority")]
    public int? ExecutionPriority { get; init; }

    /// <summary>
    /// The time the pipeline execution started, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the pipeline execution completed, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
