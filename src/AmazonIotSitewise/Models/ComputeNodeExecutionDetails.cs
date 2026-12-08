using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputeNodeExecutionDetails
{
    /// <summary>
    /// The name of the compute node.
    /// </summary>
    [JsonPropertyName("computeNodeName")]
    public required string ComputeNodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the task executed for this compute node.
    /// </summary>
    [JsonPropertyName("taskName")]
    public required string TaskName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the task.
    /// </summary>
    [JsonPropertyName("taskArn")]
    public required string TaskArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The task version that executed for this compute node.
    /// </summary>
    [JsonPropertyName("taskVersion")]
    public required string TaskVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of compute node names that this node depends on.
    /// </summary>
    [JsonPropertyName("dependsOn")]
    public required IReadOnlyList<string> DependsOn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required ComputeNodeExecutionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time the compute node execution started, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time the compute node execution completed, in Unix epoch time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The fully resolved environment variables used for this compute node execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionEnvironmentVariables")]
    public IReadOnlyDictionary<string, string>? ExecutionEnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The fully resolved mounts used for this compute node execution, after merging task-defined mounts with any execution-level mount overrides. Each mount attaches an external data source to the container filesystem at a relative path under the service-owned mount root.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionMounts")]
    public IReadOnlyList<Mount>? ExecutionMounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComputeNodeExecutionDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputeNodeName.ValueEquals(other.ComputeNodeName)
            && TaskName.ValueEquals(other.TaskName)
            && TaskArn.ValueEquals(other.TaskArn)
            && TaskVersion.ValueEquals(other.TaskVersion)
            && DependsOn.ValueEquals(other.DependsOn)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && ExecutionEnvironmentVariables.ValueEquals(other.ExecutionEnvironmentVariables)
            && ExecutionMounts.ValueEquals(other.ExecutionMounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputeNodeName);
        hash.AddValue(TaskName);
        hash.AddValue(TaskArn);
        hash.AddValue(TaskVersion);
        hash.AddValue(DependsOn);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(ExecutionEnvironmentVariables);
        hash.AddValue(ExecutionMounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
