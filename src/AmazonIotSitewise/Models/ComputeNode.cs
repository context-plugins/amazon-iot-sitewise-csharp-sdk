using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIotSitewise.Core.Extensions;
using AmazonIotSitewise.Core.Models;

namespace AmazonIotSitewise.Models;

public record ComputeNode
{
    /// <summary>
    /// The unique name for this compute node within the pipeline.
    /// </summary>
    [JsonPropertyName("computeNodeName")]
    public required string ComputeNodeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the task to execute for this compute node.
    /// </summary>
    [JsonPropertyName("taskName")]
    public required string TaskName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Environment variables specific to this compute node. These override pipeline-level environment variables with the same key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyDictionary<string, string>? EnvironmentVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of compute node names that must complete successfully before this node can start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dependsOn")]
    public IReadOnlyList<string>? DependsOn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComputeNode? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComputeNodeName.ValueEquals(other.ComputeNodeName)
            && TaskName.ValueEquals(other.TaskName)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && DependsOn.ValueEquals(other.DependsOn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComputeNodeName);
        hash.AddValue(TaskName);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(DependsOn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
