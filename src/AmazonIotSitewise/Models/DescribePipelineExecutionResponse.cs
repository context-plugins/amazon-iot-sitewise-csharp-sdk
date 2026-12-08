using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record DescribePipelineExecutionResponse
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
    /// The name of the pipeline.
    /// </summary>
    [JsonPropertyName("pipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the workspace.
    /// </summary>
    [JsonPropertyName("workspaceName")]
    public required string WorkspaceName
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
    /// The time the pipeline execution started, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public string? StartTime { get; init; }

    /// <summary>
    /// The time the pipeline execution completed, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public string? EndTime { get; init; }

    [JsonPropertyName("requestEnvironmentVariables")]
    public required ExecutionEnvironmentVariables RequestEnvironmentVariables
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requestMountOverrides")]
    public MountOverrides? RequestMountOverrides { get; init; }

    /// <summary>
    /// Scheduling priority for the execution. When not specified, defaults to lowest priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionPriority")]
    public int? ExecutionPriority { get; init; }

    /// <summary>
    /// A list of compute node execution details within this pipeline execution.
    /// </summary>
    [JsonPropertyName("computeNodeExecutionDetails")]
    public required IReadOnlyList<ComputeNodeExecutionDetails> ComputeNodeExecutionDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token to be used for the next set of paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribePipelineExecutionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineExecutionId.ValueEquals(other.PipelineExecutionId)
            && PipelineName.ValueEquals(other.PipelineName)
            && WorkspaceName.ValueEquals(other.WorkspaceName)
            && PipelineVersion.ValueEquals(other.PipelineVersion)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && RequestEnvironmentVariables.ValueEquals(other.RequestEnvironmentVariables)
            && RequestMountOverrides.ValueEquals(other.RequestMountOverrides)
            && ExecutionPriority.ValueEquals(other.ExecutionPriority)
            && ComputeNodeExecutionDetails.ValueEquals(other.ComputeNodeExecutionDetails)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineExecutionId);
        hash.AddValue(PipelineName);
        hash.AddValue(WorkspaceName);
        hash.AddValue(PipelineVersion);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(RequestEnvironmentVariables);
        hash.AddValue(RequestMountOverrides);
        hash.AddValue(ExecutionPriority);
        hash.AddValue(ComputeNodeExecutionDetails);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
